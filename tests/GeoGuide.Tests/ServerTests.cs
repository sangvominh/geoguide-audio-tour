using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using GeoGuide.Cms.Controllers.Seller;
using GeoGuide.Cms.Data.Seed;
using GeoGuide.Shared;
using Microsoft.EntityFrameworkCore;

namespace GeoGuide.Tests;

public class ServerTests(ServerFixture server) : IClassFixture<ServerFixture>
{
    [Fact]
    public async Task App_receives_places_with_both_languages()
    {
        // Other tests add places without a narration.
        var ours = PoiSeedData.All.Select(p => p.Id).ToHashSet();
        var pois = (await GetPoisAsync()).Where(p => ours.Contains(p.Id)).ToList();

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
            rule.Update(pois, poi.Latitude, poi.Longitude, 10, now, _ => true);
            var played = rule.Update(pois, poi.Latitude, poi.Longitude, 10, now + AutoPlayRule.MinimumStay, _ => true);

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

        var id = await FindIdAsync(name);
        var admin = await server.SignInAsync(ServerFixture.AdminEmail);
        await DecideAsync(admin, id, await FindVersionAsync(id));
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
            admin, "/AdminReview", new() { ["id"] = id.ToString(), ["version"] = await FindVersionAsync(id), ["note"] = "Sai dia chi" }, "/AdminReview/Reject");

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
    public async Task Admin_edits_the_sources_that_visitors_see()
    {
        var admin = await server.SignInAsync(ServerFixture.AdminEmail);
        var name = $"Địa điểm {Guid.NewGuid():N}";
        var fields = PlaceFields(name);
        fields["IsActive"] = "true";
        fields["sourceLines"] = "Báo thử | Bài về <chợ> | https://example.com/cho?a=1&b=2\nOpenStreetMap | Bản đồ | https://example.com/map | vị trí | 2026-12-28";
        Assert.Equal(HttpStatusCode.Redirect, (await ServerFixture.SubmitAsync(admin, "/PoisAdmin/Create", fields)).StatusCode);

        var poi = (await GetPoisAsync()).Single(p => p.Name == name);
        Assert.Equal(["Báo thử", "OpenStreetMap"], poi.Sources.Select(s => s.Name));
        Assert.Equal([SourceUses.Content, SourceUses.Location], poi.Sources.Select(s => s.Use));
        Assert.Equal(new DateOnly(2026, 12, 28), poi.Sources[1].AccessedOn);

        var page = await server.CreateClient().GetStringAsync(PlaceLink.PathFor(poi.Id));
        Assert.Contains("https://example.com/cho?a=1&amp;b=2", page);
        Assert.DoesNotContain("<chợ>", page);

        // Opening and saving the form again keeps them.
        var form = WebUtility.HtmlDecode(await admin.GetStringAsync($"/PoisAdmin/Edit/{poi.Id}"));
        Assert.Contains("OpenStreetMap | Bản đồ | https://example.com/map | vị trí | 2026-12-28", form);
    }

    [Theory]
    [InlineData("Chỉ có tên")]
    [InlineData("Tên | Bài | javascript:alert(1)")]
    [InlineData("Tên | Bài | https://example.com | nội dung | hôm qua")]
    public async Task A_source_without_a_usable_address_is_refused(string line)
    {
        var admin = await server.SignInAsync(ServerFixture.AdminEmail);
        var name = $"Địa điểm {Guid.NewGuid():N}";
        var fields = PlaceFields(name);
        fields["sourceLines"] = line;

        var response = await ServerFixture.SubmitAsync(admin, "/PoisAdmin/Create", fields);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(await server.QueryAsync(db => db.Pois.AnyAsync(p => p.Name == name)));
    }

    [Fact]
    public async Task Everything_we_wrote_names_its_sources()
    {
        var ours = PoiSeedData.All.Where(p => p.IsActive).Select(p => p.Id).ToHashSet();
        var pois = (await GetPoisAsync()).Where(p => ours.Contains(p.Id)).ToList();
        var stories = PoiStorySeedData.All;

        Assert.Equal(ours.Count, pois.Count);
        Assert.All(pois, poi =>
        {
            Assert.Contains(poi.Sources, s => s.Use == SourceUses.Content);
            Assert.Contains(poi.Sources, s => s.Use == SourceUses.Location);
        });
        Assert.All(stories, story =>
        {
            Assert.NotEmpty(story.Sources);
            Assert.Equal([Languages.Vietnamese, Languages.English], story.Texts.Select(t => t.LanguageCode));
            Assert.All(story.Texts, text => Assert.InRange(text.Script.Split(' ').Length, 40, 170));
        });
        Assert.All(stories.GroupBy(s => s.PoiId), group =>
            Assert.Equal(Enumerable.Range(1, group.Count()), group.Select(s => s.OrderIndex)));
        Assert.All(pois.SelectMany(p => p.Sources).Concat(stories.SelectMany(s => s.Sources)), source =>
        {
            Assert.StartsWith("https://", source.Url);
            Assert.NotEmpty(source.Name);
            Assert.NotEmpty(source.Title);
        });
    }

    [Fact]
    public async Task Stories_reach_the_app_in_order_with_their_sources()
    {
        var poi = (await GetPoisAsync())[0];
        await server.QueryAsync(async db =>
        {
            foreach (var order in (int[])[102, 101])
            {
                db.PoiStories.Add(new()
                {
                    Id = Guid.NewGuid(),
                    PoiId = poi.Id,
                    OrderIndex = order,
                    Texts = [new() { LanguageCode = "vi", Title = $"Chuyện {order}", Script = "Có thật." }],
                    Sources = [new() { Name = "Báo thử", Title = "Bài", Url = "https://example.com" }]
                });
            }

            return await db.SaveChangesAsync();
        });

        var stories = (await GetPoisAsync()).Single(p => p.Id == poi.Id).Stories;
        Assert.Equal(["Chuyện 101", "Chuyện 102"], stories.TakeLast(2).Select(s => s.Texts[0].Title));
        Assert.Equal("Báo thử", stories[^1].Sources[0].Name);

        var admin = await server.SignInAsync(ServerFixture.AdminEmail);
        Assert.Contains("Chuyện 102", WebUtility.HtmlDecode(await admin.GetStringAsync($"/PoiContentsAdmin?poiId={poi.Id}")));
    }

    [Fact]
    public async Task A_sellers_place_says_that_the_seller_wrote_it()
    {
        var name = $"Quán {Guid.NewGuid():N}";
        await SubmitPlaceAsync(await RegisterSellerAsync(), name);
        var id = await FindIdAsync(name);
        await DecideAsync(await server.SignInAsync(ServerFixture.AdminEmail), id, await FindVersionAsync(id));

        Assert.Equal("Chủ quán", (await GetPoisAsync()).Single(p => p.Name == name).Sources.Single().Name);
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

    [Fact]
    public async Task A_place_changed_during_the_review_is_not_approved()
    {
        var seller = await RegisterSellerAsync();
        var name = $"Quán {Guid.NewGuid():N}";
        await SubmitPlaceAsync(seller, name);
        var id = await FindIdAsync(name);
        var versionTheAdminRead = await FindVersionAsync(id);

        await ServerFixture.SubmitAsync(seller, $"/OwnerPortal/Pois/Edit/{id}", PlaceFields(name));
        var admin = await server.SignInAsync(ServerFixture.AdminEmail);
        await DecideAsync(admin, id, versionTheAdminRead);

        Assert.DoesNotContain(await GetPoisAsync(), p => p.Name == name);
    }

    [Fact]
    public async Task The_same_listen_arriving_many_times_at_once_is_counted_once()
    {
        var client = server.CreateClient();
        var log = await NewLogAsync();

        var responses = await Task.WhenAll(Enumerable.Range(0, 20)
            .Select(_ => client.PostAsJsonAsync(ApiRoutes.PlaybackLogs, log)));

        Assert.All(responses, response => Assert.Equal(HttpStatusCode.NoContent, response.StatusCode));
        Assert.Equal(1, await server.QueryAsync(db => db.PlaybackLogs.CountAsync(l => l.Id == log.Id)));
    }

    [Fact]
    public async Task A_listen_that_cannot_be_true_or_stored_is_refused()
    {
        var client = server.CreateClient();
        var log = await NewLogAsync();

        var future = await client.PostAsJsonAsync(ApiRoutes.PlaybackLogs, log with { PlayedAt = DateTimeOffset.UtcNow.AddDays(2) });
        var badText = await client.PostAsJsonAsync(ApiRoutes.PlaybackLogs, log with { DeviceId = "a\0b" });

        Assert.Equal(HttpStatusCode.BadRequest, future.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, badText.StatusCode);
    }

    [Fact]
    public async Task Too_many_listens_from_one_address_do_not_stop_other_visitors()
    {
        var flood = server.CreateClient();
        var log = await NewLogAsync();
        var last = HttpStatusCode.OK;
        for (var i = 0; i < 200 && last != HttpStatusCode.TooManyRequests; i++)
        {
            last = (await flood.PostAsJsonAsync(ApiRoutes.PlaybackLogs, log)).StatusCode;
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, last);
        Assert.Equal(HttpStatusCode.NoContent, (await server.CreateClient().PostAsJsonAsync(ApiRoutes.PlaybackLogs, log)).StatusCode);
    }

    [Fact]
    public async Task Guessing_passwords_is_stopped_without_locking_the_admin_out()
    {
        var guesser = server.CreateClient(new() { AllowAutoRedirect = false });
        var last = HttpStatusCode.OK;
        for (var i = 0; i < 30 && last == HttpStatusCode.OK; i++)
        {
            var response = await ServerFixture.SubmitAsync(guesser, "/Account/Login",
                new() { ["Email"] = ServerFixture.AdminEmail, ["Password"] = "Wrong_Password1" });
            last = response.StatusCode;
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, last);
        await server.SignInAsync(ServerFixture.AdminEmail);
    }

    [Fact]
    public async Task A_seller_changes_the_password()
    {
        var seller = await RegisterSellerAsync();
        Dictionary<string, string> fields = new()
        {
            ["CurrentPassword"] = "Wrong_Password1",
            ["NewPassword"] = "Another_Password456",
            ["ConfirmPassword"] = "Another_Password456"
        };

        var wrong = await ServerFixture.SubmitAsync(seller, "/Account/ChangePassword", fields);
        fields["CurrentPassword"] = ServerFixture.Password;
        var right = await ServerFixture.SubmitAsync(seller, "/Account/ChangePassword", fields);

        Assert.Equal(HttpStatusCode.OK, wrong.StatusCode);
        Assert.Equal(HttpStatusCode.Redirect, right.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await seller.GetAsync("/OwnerPortal/Pois/Create")).StatusCode);
    }

    [Fact]
    public async Task A_seller_cannot_fill_the_review_list_or_send_a_huge_text()
    {
        var seller = await RegisterSellerAsync();
        var huge = PlaceFields("Quán");
        huge["Description"] = new string('a', 3001);
        Assert.Equal(HttpStatusCode.OK, (await ServerFixture.SubmitAsync(seller, "/OwnerPortal/Pois/Create", huge)).StatusCode);

        for (var i = 0; i < OwnerPortalController.MaxPendingPois; i++)
        {
            await SubmitPlaceAsync(seller, $"Quán {Guid.NewGuid():N}");
        }

        var oneMore = await ServerFixture.SubmitAsync(seller, "/OwnerPortal/Pois/Create", PlaceFields("Quán"));
        Assert.Equal(HttpStatusCode.OK, oneMore.StatusCode);
    }

    [Fact]
    public async Task Registering_twice_at_once_creates_one_account()
    {
        var fields = SellerFields();

        var responses = await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => ServerFixture.SubmitAsync(
            server.CreateClient(new() { AllowAutoRedirect = false }), "/OwnerPortal/Register", new(fields))));

        Assert.Single(responses, response => response.StatusCode == HttpStatusCode.Redirect);
        Assert.Equal(3, responses.Count(response => response.StatusCode == HttpStatusCode.OK));
    }

    [Theory]
    [InlineData("0001-01-01", "9999-12-31")]
    [InlineData("9999-12-31", "9999-12-31")]
    public async Task Statistics_open_for_any_dates(string start, string end)
    {
        var admin = await server.SignInAsync(ServerFixture.AdminEmail);
        var response = await admin.GetAsync($"/AnalyticsAdmin?startDate={start}&endDate={end}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Only_the_server_can_read_the_tables()
    {
        var open = await server.QueryAsync(db => db.Database
            .SqlQuery<string>($"SELECT relname::text AS \"Value\" FROM pg_class WHERE relnamespace = 'public'::regnamespace AND relkind = 'r' AND NOT relrowsecurity")
            .ToListAsync());
        Assert.Empty(open);
    }

    [Fact]
    public async Task A_locked_seller_cannot_sign_in_and_the_places_are_hidden()
    {
        var (seller, email) = await RegisterSellerWithEmailAsync();
        var name = $"Quán {Guid.NewGuid():N}";
        await SubmitPlaceAsync(seller, name);
        var id = await FindIdAsync(name);
        var admin = await server.SignInAsync(ServerFixture.AdminEmail);
        await DecideAsync(admin, id, await FindVersionAsync(id));
        Assert.Contains(await GetPoisAsync(), p => p.Name == name);

        var userId = await FindUserIdAsync(email);
        await ServerFixture.SubmitAsync(admin, "/SellersAdmin", new() { ["id"] = userId, ["hidePlaces"] = "true" }, "/SellersAdmin/Lock");
        Assert.DoesNotContain(await GetPoisAsync(), p => p.Name == name);
        Assert.Contains(name, WebUtility.HtmlDecode(await admin.GetStringAsync("/AdminReview")));
        Assert.Equal(HttpStatusCode.OK, (await TrySignInAsync(email, ServerFixture.Password)).StatusCode);

        await ServerFixture.SubmitAsync(admin, "/SellersAdmin", new() { ["id"] = userId }, "/SellersAdmin/Unlock");
        await server.SignInAsync(email);
    }

    [Fact]
    public async Task A_seller_signs_in_with_the_password_the_admin_created()
    {
        var (_, email) = await RegisterSellerWithEmailAsync();
        var admin = await server.SignInAsync(ServerFixture.AdminEmail);

        await ServerFixture.SubmitAsync(
            admin, "/SellersAdmin", new() { ["id"] = await FindUserIdAsync(email) }, "/SellersAdmin/ResetPassword");
        var page = WebUtility.HtmlDecode(await admin.GetStringAsync("/SellersAdmin"));
        var password = Regex.Match(page, $"Mật khẩu mới của {Regex.Escape(email)}: (\\S+)").Groups[1].Value;

        Assert.Equal(HttpStatusCode.OK, (await TrySignInAsync(email, ServerFixture.Password)).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect, (await TrySignInAsync(email, password)).StatusCode);
    }

    [Fact]
    public async Task The_admin_account_cannot_be_locked()
    {
        var admin = await server.SignInAsync(ServerFixture.AdminEmail);
        var response = await ServerFixture.SubmitAsync(admin, "/Account/ChangePassword",
            new() { ["id"] = await FindUserIdAsync(ServerFixture.AdminEmail) }, "/SellersAdmin/Lock");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        await server.SignInAsync(ServerFixture.AdminEmail);
    }

    private Task<string> FindUserIdAsync(string email) =>
        server.QueryAsync(db => db.Users.Where(u => u.Email == email).Select(u => u.Id).SingleAsync());

    private Task<HttpResponseMessage> TrySignInAsync(string email, string password) => ServerFixture.SubmitAsync(
        server.CreateClient(new() { AllowAutoRedirect = false }),
        "/Account/Login", new() { ["Email"] = email, ["Password"] = password });

    private static readonly string[] AdminPages =
        ["/PoisAdmin", "/PoisAdmin/Create", "/AdminReview", "/AnalyticsAdmin", "/ToursAdmin", "/ToursAdmin/Create", "/SellersAdmin", "/PlaceQrAdmin"];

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

    private async Task<HttpClient> RegisterSellerAsync() => (await RegisterSellerWithEmailAsync()).Client;

    private async Task<(HttpClient Client, string Email)> RegisterSellerWithEmailAsync()
    {
        var fields = SellerFields();
        var response = await ServerFixture.SubmitAsync(
            server.CreateClient(new() { AllowAutoRedirect = false }), "/OwnerPortal/Register", fields);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        return (await server.SignInAsync(fields["Email"]), fields["Email"]);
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

    private Task<string> FindVersionAsync(Guid id) =>
        server.QueryAsync(async db => (await db.Pois.SingleAsync(p => p.Id == id)).UpdatedAt.UtcTicks.ToString());

    private static async Task DecideAsync(HttpClient admin, Guid id, string version)
    {
        var response = await ServerFixture.SubmitAsync(
            admin, "/AdminReview", new() { ["id"] = id.ToString(), ["version"] = version }, "/AdminReview/Approve");
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }
}
