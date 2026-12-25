using System.Net;
using System.Net.Http.Json;
using GeoGuide.Shared;
using Microsoft.EntityFrameworkCore;

namespace GeoGuide.Tests;

public class ServerTests(ServerFixture server) : IClassFixture<ServerFixture>
{
    [Fact]
    public async Task App_receives_places_with_both_languages()
    {
        var pois = await GetPoisAsync();

        Assert.NotEmpty(pois);
        Assert.All(pois, poi =>
        {
            Assert.Contains(poi.Contents, c => c.LanguageCode == Languages.Vietnamese && c.Script is not null);
            Assert.Contains(poi.Contents, c => c.LanguageCode == Languages.English && c.Script is not null);
        });
    }

    [Fact]
    public async Task Standing_at_a_place_starts_that_place()
    {
        var pois = await GetPoisAsync();

        Assert.All(pois, poi =>
        {
            var rule = new AutoPlayRule();
            var now = DateTimeOffset.UnixEpoch;
            rule.Update(pois, poi.Latitude, poi.Longitude, 10, now);
            var played = rule.Update(pois, poi.Latitude, poi.Longitude, 10, now + AutoPlayRule.MinimumStay);

            Assert.Equal((poi.Latitude, poi.Longitude), (played?.Latitude, played?.Longitude));
        });
    }

    [Fact]
    public async Task A_listen_sent_twice_is_counted_once()
    {
        var client = server.CreateClient();
        var log = await NewLogAsync();

        for (var i = 0; i < 2; i++)
        {
            var response = await client.PostAsJsonAsync(ApiRoutes.PlaybackLogs, log);
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

        Assert.Equal(1, await server.QueryAsync(db => db.PlaybackLogs.CountAsync(l => l.Id == log.Id)));
    }

    [Fact]
    public async Task A_wrong_listen_is_refused()
    {
        var client = server.CreateClient();
        var log = await NewLogAsync();

        var wrongType = await client.PostAsJsonAsync(ApiRoutes.PlaybackLogs, log with { TriggerType = "other" });
        var unknownPlace = await client.PostAsJsonAsync(ApiRoutes.PlaybackLogs, log with { PoiId = Guid.NewGuid() });

        Assert.Equal(HttpStatusCode.BadRequest, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownPlace.StatusCode);
    }

    [Fact]
    public async Task A_sellers_place_reaches_the_app_only_when_approved()
    {
        var seller = await RegisterSellerAsync();
        var name = $"Quán {Guid.NewGuid():N}";
        await SubmitPlaceAsync(seller, name);
        Assert.DoesNotContain(await GetPoisAsync(), p => p.Name == name);

        var id = await server.QueryAsync(db => db.Pois.Where(p => p.Name == name).Select(p => p.Id).SingleAsync());
        var admin = await server.SignInAsync(ServerFixture.AdminEmail);
        await ApproveAsync(admin, id);
        Assert.Contains(await GetPoisAsync(), p => p.Name == name);

        // A change is reviewed again before visitors can hear it.
        var editPage = $"/OwnerPortal/Pois/Edit/{id}";
        var edited = await ServerFixture.SubmitAsync(seller, editPage, PlaceFields(name, id));
        Assert.Equal(HttpStatusCode.Redirect, edited.StatusCode);
        Assert.DoesNotContain(await GetPoisAsync(), p => p.Name == name);
    }

    [Fact]
    public async Task A_seller_cannot_open_admin_pages_or_another_sellers_place()
    {
        var owner = await RegisterSellerAsync();
        var name = $"Quán {Guid.NewGuid():N}";
        await SubmitPlaceAsync(owner, name);
        var id = await server.QueryAsync(db => db.Pois.Where(p => p.Name == name).Select(p => p.Id).SingleAsync());

        var other = await RegisterSellerAsync();
        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync($"/OwnerPortal/Pois/Edit/{id}")).StatusCode);
        foreach (var page in AdminPages)
        {
            Assert.Equal(HttpStatusCode.Redirect, (await other.GetAsync(page)).StatusCode);
        }
    }

    [Fact]
    public async Task A_seller_can_retry_after_a_refused_password()
    {
        var client = server.CreateClient(new() { AllowAutoRedirect = false });
        var fields = SellerFields();

        fields["Password"] = fields["ConfirmPassword"] = "onlylowercase";
        var refused = await ServerFixture.SubmitAsync(client, "/OwnerPortal/Register", fields);
        Assert.Equal(HttpStatusCode.OK, refused.StatusCode);

        fields["Password"] = fields["ConfirmPassword"] = ServerFixture.Password;
        var accepted = await ServerFixture.SubmitAsync(client, "/OwnerPortal/Register", fields);
        Assert.Equal(HttpStatusCode.Redirect, accepted.StatusCode);
    }

    [Fact]
    public async Task Admin_edits_what_the_phone_reads()
    {
        var admin = await server.SignInAsync(ServerFixture.AdminEmail);
        var content = await server.QueryAsync(db => db.PoiAudios.FirstAsync(c => c.LanguageCode == "vi" && c.Poi!.IsActive));
        var script = $"Lời giới thiệu mới {Guid.NewGuid():N}";

        var response = await ServerFixture.SubmitAsync(admin, $"/PoiContentsAdmin/Edit/{content.Id}", new()
        {
            ["Id"] = content.Id.ToString(),
            ["PoiId"] = content.PoiId.ToString(),
            ["LanguageCode"] = "vi",
            ["ContentType"] = content.ContentType.ToString(),
            ["TtsContent"] = script
        });

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains(await GetPoisAsync(), p => p.Contents.Any(c => c.Script == script));
    }

    [Fact]
    public async Task Every_admin_page_opens()
    {
        var admin = await server.SignInAsync(ServerFixture.AdminEmail);
        var id = (await GetPoisAsync())[0].Id;

        foreach (var page in (string[])[.. AdminPages, "/", $"/PoisAdmin/Edit/{id}", $"/PoiContentsAdmin?poiId={id}", $"/PoiContentsAdmin/Create?poiId={id}"])
        {
            var response = await admin.GetAsync(page);
            Assert.True(response.StatusCode == HttpStatusCode.OK, $"{page}: {response.StatusCode}");
        }
    }

    private static readonly string[] AdminPages =
        ["/PoisAdmin", "/PoisAdmin/Create", "/AdminReview", "/AnalyticsAdmin", "/ToursAdmin"];

    private async Task<List<PoiDto>> GetPoisAsync() =>
        await server.CreateClient().GetFromJsonAsync<List<PoiDto>>(ApiRoutes.Pois) ?? [];

    private async Task<PlaybackLogDto> NewLogAsync() => new()
    {
        Id = Guid.NewGuid(),
        PoiId = (await GetPoisAsync())[0].Id,
        PlayedAt = DateTimeOffset.Now,
        TriggerType = TriggerTypes.Gps,
        DurationSeconds = 12,
        DeviceId = "test"
    };

    private async Task<HttpClient> RegisterSellerAsync()
    {
        var fields = SellerFields();
        var response = await ServerFixture.SubmitAsync(
            server.CreateClient(new() { AllowAutoRedirect = false }), "/OwnerPortal/Register", fields);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        return await server.SignInAsync(fields["Email"]);
    }

    private static Dictionary<string, string> SellerFields()
    {
        var slug = $"quan-{Guid.NewGuid():N}";
        return new()
        {
            ["TenantName"] = "Quán Ốc",
            ["TenantSlug"] = slug,
            ["OwnerDisplayName"] = "Chủ quán",
            ["Email"] = $"{slug}@example.com",
            ["Password"] = ServerFixture.Password,
            ["ConfirmPassword"] = ServerFixture.Password
        };
    }

    private static async Task SubmitPlaceAsync(HttpClient seller, string name)
    {
        var response = await ServerFixture.SubmitAsync(seller, "/OwnerPortal/Pois/Create", PlaceFields(name));
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    private static Dictionary<string, string> PlaceFields(string name, Guid? id = null)
    {
        var fields = new Dictionary<string, string>
        {
            ["Name"] = name,
            ["Description"] = "Quán ốc lâu năm.",
            ["Latitude"] = "10.7601",
            ["Longitude"] = "106.7035"
        };
        if (id is not null)
        {
            fields["Id"] = id.Value.ToString();
        }

        return fields;
    }

    private static async Task ApproveAsync(HttpClient admin, Guid id)
    {
        var response = await ServerFixture.SubmitAsync(
            admin, "/AdminReview", new() { ["id"] = id.ToString() }, "/AdminReview/Approve");
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }
}
