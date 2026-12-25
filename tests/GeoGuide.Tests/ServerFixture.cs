using System.Net;
using System.Text.RegularExpressions;
using GeoGuide.Cms.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace GeoGuide.Tests;

/// <summary>
/// Runs the real server on a new PostgreSQL database, which is deleted afterwards.
/// Set TEST_POSTGRES when PostgreSQL is not at localhost with the development password.
/// </summary>
public sealed class ServerFixture : WebApplicationFactory<Program>
{
    public const string AdminEmail = "admin@geoguide.local";
    public const string Password = "Test_Password123";

    private readonly string _connectionString = new NpgsqlConnectionStringBuilder(
        Environment.GetEnvironmentVariable("TEST_POSTGRES") ?? "Host=localhost;Username=postgres;Password=1234")
    {
        Database = $"geoguide_test_{Guid.NewGuid():N}"
    }.ConnectionString;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:DefaultConnection", _connectionString);
        builder.UseSetting("CmsBootstrap:Admin:Password", Password);
    }

    /// <summary>Gives every client its own address, because the server limits requests per address.</summary>
    protected override void ConfigureClient(HttpClient client)
    {
        base.ConfigureClient(client);
        client.DefaultRequestHeaders.Add("CF-Connecting-IP", new IPAddress(Random.Shared.NextInt64(1, uint.MaxValue)).ToString());
    }

    public async Task<T> QueryAsync<T>(Func<ApplicationDbContext, Task<T>> query)
    {
        await using var scope = Services.CreateAsyncScope();
        return await query(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>());
    }

    public async Task<HttpClient> SignInAsync(string email)
    {
        var client = CreateClient(new() { AllowAutoRedirect = false });
        var response = await SubmitAsync(client, "/Account/Login", new() { ["Email"] = email, ["Password"] = Password });
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        return client;
    }

    /// <summary>Opens a page and submits its form, like a browser does.</summary>
    public static async Task<HttpResponseMessage> SubmitAsync(
        HttpClient client, string page, Dictionary<string, string> fields, string? action = null)
    {
        var html = await client.GetStringAsync(page);
        var token = Regex.Match(html, "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"");
        fields["__RequestVerificationToken"] = token.Groups[1].Value;
        return await client.PostAsync(action ?? page, new FormUrlEncodedContent(fields));
    }

    public override async ValueTask DisposeAsync()
    {
        await QueryAsync(db => db.Database.EnsureDeletedAsync());
        await base.DisposeAsync();
    }
}
