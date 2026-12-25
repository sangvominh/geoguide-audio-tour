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

        var id = await FindIdAsync(name);
        var admin = await server.SignInAsync(ServerFixture.AdminEmail);
        await ApproveAsync(admin, id);
        Assert.Contains(await GetPoisAsync(), p => p.Name == name);

        // A change is reviewed again before visitors can hear it.
        var editPage = $"/OwnerPortal/Pois/Edit/{id}";
        var edited = await ServerFixture.SubmitAsync(seller, editPage, PlaceFields(name));
        Assert.Equal(HttpStatusCode.Redirect, edited.StatusCode);
        Assert.DoesNotContain(await GetPoisAsync(), p => p.Name == name);
    }

    [Fact]
    public async Task A_seller_reads_why_a_place_was_refused()
    {
        var seller = await RegisterSellerAsync();
        var name = $"Quán {Guid.NewGuid():N}";
        await SubmitPlaceAsync(seller, name);
        var id = await FindIdAsync(name);

        var admin = await server.SignInAsync(ServerFixture.AdminEmail);
        await ServerFixture.SubmitAsync(
            admin, "/AdminReview", new() { ["id"] = id.ToString(), ["note"] = "Sai dia chi" }, "/AdminReview/Reject");

        Assert.Contains("Sai dia chi", await seller.GetStringAsync("/OwnerPortal"));
        Assert.DoesNotContain(await GetPoisAsync(), p => p.Name == name);

        await ServerFixture.SubmitAsync(seller, $"/OwnerPortal/Pois/Edit/{id}", PlaceFields(name));
        Assert.DoesNotContain("Sai dia chi", await seller.GetStringAsync("/OwnerPortal"));
    }

    [Theory]
    [InlineData("0", "0")]
    [InlineData("", "")]
    public async Task A_place_without_a_position_is_refused(string latitude, string longitude)
    {
        var name = $"Quán {Guid.NewGuid():N}";
        var fields = PlaceFields(name);
        fields["Latitude"] = latitude;
        fields["Longitude"] = longitude;

        var seller = await RegisterSellerAsync();
        var fromSeller = await ServerFixture.SubmitAsync(seller, "/OwnerPortal/Pois/Create", fields);
        var admin = await server.SignInAsync(ServerFixture.AdminEmail);
        var fromAdmin = await ServerFixture.SubmitAsync(admin, "/PoisAdmin/Create", fields);

        Assert.Equal(HttpStatusCode.OK, fromSeller.StatusCode);
        Assert.Equal(HttpStatusCode.OK, fromAdmin.StatusCode);
        Assert.False(await server.QueryAsync(db => db.Pois.AnyAsync(p => p.Name == name)));
    }

    [Fact]
    public async Task A_second_narration_in_the_same_language_is_refused()
    {
        var admin = await server.SignInAsync(ServerFixture.AdminEmail);
        var id = (await GetPoisAsync())[0].Id;

        var response = await ServerFixture.SubmitAsync(admin, $"/PoiContentsAdmin/Create?poiId={id}", new()
        {
            ["PoiId"] = id.ToString(),
            ["LanguageCode"] = "vi",
            ["TtsContent"] = "Lời thứ hai"
        }, "/PoiContentsAdmin/Create");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, await server.QueryAsync(db => db.PoiAudios.CountAsync(c => c.PoiId == id && c.LanguageCode == "vi")));
    }

    [Fact]
    public async Task Listens_are_counted_by_the_day_in_Vietnam()
    {
        // 23:30 UTC on 1 March is already 2 March in Vietnam.
        var log = await NewLogAsync() with { PlayedAt = new(2020, 3, 1, 23, 30, 0, TimeSpan.Zero) };
        await server.CreateClient().PostAsJsonAsync(ApiRoutes.PlaybackLogs, log);

        var admin = await server.SignInAsync(ServerFixture.AdminEmail);
        const string noListens = "colspan=\"3\"";
        Assert.Contains(noListens, await admin.GetStringAsync("/AnalyticsAdmin?startDate=2020-03-01&endDate=2020-03-01"));
        Assert.DoesNotContain(noListens, await admin.GetStringAsync("/AnalyticsAdmin?startDate=2020-03-02&endDate=2020-03-02"));
    }

    [Fact]
    public async Task A_missing_page_is_explained_but_the_api_only_sends_the_status()
    {
        var client = server.CreateClient();
        var page = await client.GetAsync("/khong-co");
        var api = await client.GetAsync("/api/khong-co");

        Assert.Equal(HttpStatusCode.NotFound, page.StatusCode);
        Assert.NotEmpty(await page.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.NotFound, api.StatusCode);
        Assert.Empty(await api.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task A_seller_cannot_open_admin_pages_or_another_sellers_place()
    {
        var owner = await RegisterSellerAsync();
        var name = $"Quán {Guid.NewGuid():N}";
        await SubmitPlaceAsync(owner, name);
        var id = await FindIdAsync(name);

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

    [Fact]
    public async Task A_visitor_opens_the_address_in_the_printed_code_without_an_account()
    {
        var poi = (await GetPoisAsync())[0];
        var admin = await server.SignInAsync(ServerFixture.AdminEmail);
        var address = $"http://localhost{PlaceLink.PathFor(poi.Id)}";
        Assert.Contains(address, await admin.GetStringAsync($"/PlaceQrAdmin?poiId={poi.Id}"));

        var visitor = server.CreateClient();
        foreach (var language in (string[])[Languages.Vietnamese, Languages.English])
        {
            var html = WebUtility.HtmlDecode(await visitor.GetStringAsync($"{address}?lang={language}"));
            Assert.Contains(Narration.For(poi, language).Text, html);
        }
    }

    [Fact]
    public async Task A_place_that_is_not_published_has_no_page_and_no_code()
    {
        var name = $"Quán {Guid.NewGuid():N}";
        await SubmitPlaceAsync(await RegisterSellerAsync(), name);
        var id = await FindIdAsync(name);
        var admin = await server.SignInAsync(ServerFixture.AdminEmail);

        Assert.Equal(HttpStatusCode.NotFound, (await server.CreateClient().GetAsync(PlaceLink.PathFor(id))).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await admin.GetAsync($"/PlaceQrAdmin?poiId={id}")).StatusCode);
    }

    [Fact]
    public async Task A_listen_from_a_code_is_counted()
    {
        var log = await NewLogAsync() with { TriggerType = TriggerTypes.Qr };
        var response = await server.CreateClient().PostAsJsonAsync(ApiRoutes.PlaybackLogs, log);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    private static readonly string[] AdminPages =
        ["/PoisAdmin", "/PoisAdmin/Create", "/AdminReview", "/AnalyticsAdmin", "/ToursAdmin", "/PlaceQrAdmin"];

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

    private static Dictionary<string, string> PlaceFields(string name) => new()
    {
        ["Name"] = name,
        ["CategoryLabel"] = "Ẩm thực",
        ["Description"] = "Quán ốc lâu năm.",
        ["Latitude"] = "10.7601",
        ["Longitude"] = "106.7035"
    };

    private Task<Guid> FindIdAsync(string name) =>
        server.QueryAsync(db => db.Pois.Where(p => p.Name == name).Select(p => p.Id).SingleAsync());

    private static async Task ApproveAsync(HttpClient admin, Guid id)
    {
        var response = await ServerFixture.SubmitAsync(
            admin, "/AdminReview", new() { ["id"] = id.ToString() }, "/AdminReview/Approve");
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }
}
