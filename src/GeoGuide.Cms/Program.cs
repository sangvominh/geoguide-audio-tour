using GeoGuide.Cms.Data;
using GeoGuide.Cms.Models;
using GeoGuide.Cms.Security;
using GeoGuide.Cms.Web;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? builder.Configuration["POSTGRES_CONNECTION"]
    ?? "Host=localhost;Port=5432;Database=geoguide_cms;Username=postgres;Password=1234";

var database = new NpgsqlConnectionStringBuilder(connectionString);
// Supabase's free plan lets about 15 connections in, and a deploy runs the old and the new server together.
// More requests than this wait for a free connection instead of being refused.
database.MaxPoolSize = Math.Min(database.MaxPoolSize, 7);

builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = RequestLimits.MaxBodyBytes);
builder.Services.AddRateLimiter(RequestLimits.Configure);
builder.Services.AddOutputCache(AppContentCache.Configure);
builder.Services.AddSingleton<AppContentCache>();
builder.Services.AddDbContext<ApplicationDbContext>((services, options) => options
    .UseNpgsql(database.ConnectionString, postgres => postgres.EnableRetryOnFailure(3))
    .AddInterceptors(services.GetRequiredService<AppContentCache>()));
builder.Services.Configure<CmsBootstrapOptions>(
    builder.Configuration.GetSection(CmsBootstrapOptions.SectionName));
builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 10;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddClaimsPrincipalFactory<DisplayNameClaims>()
    .AddErrorDescriber<VietnameseIdentityErrors>()
    .AddDefaultTokenProviders();
// Keep login cookies valid when the server restarts on a host without a persistent disk.
builder.Services.AddDataProtection()
    .SetApplicationName("GeoGuide.Cms")
    .PersistKeysToDbContext<ApplicationDbContext>();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Login";
});
// A locked account or a changed password ends the other logins within this time. The default is 30 minutes.
builder.Services.Configure<SecurityStampValidatorOptions>(options => options.ValidationInterval = TimeSpan.FromMinutes(1));
builder.Services.AddAntiforgery(options => options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest);
builder.Services.AddControllersWithViews(VietnameseValidationMessages.Configure);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.Use((context, next) =>
{
    var headers = context.Response.Headers;
    headers.XContentTypeOptions = "nosniff";
    // Another site must not show the admin pages in a frame and trick the admin into clicking.
    headers.ContentSecurityPolicy = "frame-ancestors 'none'; object-src 'none'; base-uri 'self'";
    return next(context);
});

// Pages explain an error such as 404. The app only needs the status code.
app.UseWhen(
    context => !context.Request.Path.StartsWithSegments("/api"),
    pages => pages.UseStatusCodePagesWithReExecute("/Home/Error", "?code={0}"));

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.UseOutputCache();

app.UseStaticFiles();
app.MapStaticAssets();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

await DatabaseInitializer.MigrateAsync(app.Services);

app.Run();
