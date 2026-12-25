using System.Net;
using System.Net.Http.Json;
using GeoGuide.Shared;
using Microsoft.EntityFrameworkCore;

namespace GeoGuide.Tests;

public class TourTests(ServerFixture server) : IClassFixture<ServerFixture>
{
    [Fact]
    public async Task App_receives_the_stops_in_the_order_the_admin_chose()
    {
        var admin = await server.SignInAsync(ServerFixture.AdminEmail);
        var places = await PlaceIdsAsync(4);
        var name = NewName();

        await SaveAsync(admin, "/ToursAdmin/Create", name, [places[2], places[0], places[1]]);
        var tour = await FindAsync(name);
        Assert.Equal([places[2], places[0], places[1]], tour!.PoiIds);

        // Reorder, remove one and add one in a single save.
        await SaveAsync(admin, $"/ToursAdmin/Edit/{tour.Id}", name, [places[1], places[3], places[2]]);
        Assert.Equal([places[1], places[3], places[2]], (await FindAsync(name))!.PoiIds);
    }

    [Fact]
    public async Task A_hidden_or_deleted_tour_does_not_reach_the_app()
    {
        var admin = await server.SignInAsync(ServerFixture.AdminEmail);
        var places = await PlaceIdsAsync(2);
        var name = NewName();

        await SaveAsync(admin, "/ToursAdmin/Create", name, places, isActive: false);
        Assert.Null(await FindAsync(name));

        var id = await server.QueryAsync(db => db.Tours.Where(t => t.Name == name).Select(t => t.Id).SingleAsync());
        await SaveAsync(admin, $"/ToursAdmin/Edit/{id}", name, places);
        Assert.NotNull(await FindAsync(name));

        await ServerFixture.SubmitAsync(admin, $"/ToursAdmin/Delete/{id}", []);
        Assert.Null(await FindAsync(name));
    }

    [Fact]
    public async Task A_place_taken_off_the_app_leaves_the_tour_too()
    {
        var admin = await server.SignInAsync(ServerFixture.AdminEmail);
        var places = await PlaceIdsAsync(3);
        var name = NewName();
        await SaveAsync(admin, "/ToursAdmin/Create", name, places);

        await SetActiveAsync(places[1], false);
        try
        {
            Assert.Equal([places[0], places[2]], (await FindAsync(name))!.PoiIds);

            await SetActiveAsync(places[0], false);
            Assert.Null(await FindAsync(name));
        }
        finally
        {
            await SetActiveAsync(places[0], true);
            await SetActiveAsync(places[1], true);
        }
    }

    [Fact]
    public async Task A_shown_tour_needs_two_places()
    {
        var admin = await server.SignInAsync(ServerFixture.AdminEmail);
        var name = NewName();

        // The same place twice is one place.
        var place = (await PlaceIdsAsync(1))[0];
        var response = await SubmitAsync(admin, "/ToursAdmin/Create", name, [place, place], isActive: true);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(await server.QueryAsync(db => db.Tours.AnyAsync(t => t.Name == name)));
    }

    private static string NewName() => $"Tour {Guid.NewGuid():N}";

    private async Task<TourDto?> FindAsync(string name) =>
        (await server.CreateClient().GetFromJsonAsync<List<TourDto>>(ApiRoutes.Tours))!.SingleOrDefault(t => t.Name == name);

    private async Task<Guid[]> PlaceIdsAsync(int count) =>
        (await server.CreateClient().GetFromJsonAsync<List<PoiDto>>(ApiRoutes.Pois))!.Take(count).Select(p => p.Id).ToArray();

    private Task<int> SetActiveAsync(Guid id, bool isActive) => server.QueryAsync(async db =>
    {
        (await db.Pois.SingleAsync(p => p.Id == id)).IsActive = isActive;
        return await db.SaveChangesAsync();
    });

    private static async Task SaveAsync(HttpClient admin, string page, string name, Guid[] stops, bool isActive = true)
    {
        var response = await SubmitAsync(admin, page, name, stops, isActive);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    private static Task<HttpResponseMessage> SubmitAsync(HttpClient admin, string page, string name, Guid[] stops, bool isActive)
    {
        var fields = new Dictionary<string, string> { ["Name"] = name, ["IsActive"] = isActive ? "true" : "false" };
        for (var i = 0; i < stops.Length; i++)
        {
            fields[$"StopIds[{i}]"] = stops[i].ToString();
        }

        return ServerFixture.SubmitAsync(admin, page, fields);
    }
}
