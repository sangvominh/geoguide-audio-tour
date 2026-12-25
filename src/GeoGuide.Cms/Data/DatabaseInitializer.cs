using GeoGuide.Cms.Models;
using GeoGuide.Cms.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace GeoGuide.Cms.Data;

public static class DatabaseInitializer
{
    public static async Task MigrateAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.MigrateAsync();
        await CloseSupabaseDataApiAsync(dbContext);

        await SeedIdentityAsync(scope.ServiceProvider);
    }

    /// <summary>
    /// Supabase can publish every table through its own web API unless row level security is on.
    /// With it on and no policy, only this server, which owns the tables, can read them.
    /// </summary>
    private static Task CloseSupabaseDataApiAsync(ApplicationDbContext dbContext) =>
        dbContext.Database.ExecuteSqlRawAsync("""
            DO $$
            DECLARE name text;
            BEGIN
                FOR name IN
                    SELECT oid::regclass::text FROM pg_class
                    WHERE relnamespace = current_schema()::regnamespace
                        AND relkind = 'r' AND NOT relrowsecurity
                        AND pg_get_userbyid(relowner) = current_user
                LOOP
                    EXECUTE 'ALTER TABLE ' || name || ' ENABLE ROW LEVEL SECURITY';
                END LOOP;
            END $$;
            """);

    private static async Task SeedIdentityAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var options = services.GetRequiredService<IOptions<CmsBootstrapOptions>>().Value;
        var isDevelopment = services.GetRequiredService<IHostEnvironment>().IsDevelopment();

        foreach (var roleName in CmsRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        await EnsureTenantUserAsync(userManager, options.Tenant, isDevelopment);
        await EnsureTenantUserAsync(userManager, options.VinhKhanhTenant, isDevelopment);
        await EnsureAdminUserAsync(userManager, options, isDevelopment);
    }

    private static async Task EnsureAdminUserAsync(UserManager<ApplicationUser> userManager, CmsBootstrapOptions options, bool isDevelopment)
    {
        var admin = await userManager.FindByEmailAsync(options.Admin.Email);
        if (admin is null)
        {
            if (string.IsNullOrWhiteSpace(options.Admin.Password))
            {
                throw new InvalidOperationException("Set CmsBootstrap__Admin__Password to create the first admin account.");
            }

            RefusePublishedPassword(options.Admin, isDevelopment);
            admin = new ApplicationUser
            {
                UserName = options.Admin.Email,
                Email = options.Admin.Email,
                DisplayName = options.Admin.DisplayName,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(admin, options.Admin.Password);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Unable to seed admin user: {string.Join(", ", result.Errors.Select(error => error.Description))}");
            }
        }

        if (!await userManager.IsInRoleAsync(admin, CmsRoles.SystemAdmin))
        {
            await userManager.AddToRoleAsync(admin, CmsRoles.SystemAdmin);
        }
    }

    /// <summary>The sample passwords are in the public repository, so they only protect a developer's own computer.</summary>
    private static void RefusePublishedPassword(BootstrapUserOptions user, bool isDevelopment)
    {
        if (!isDevelopment && user.Password.StartsWith("ChangeThis_", StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"Choose another password for {user.Email}: this one is public.");
        }
    }

    private static async Task EnsureTenantUserAsync(UserManager<ApplicationUser> userManager, BootstrapTenantOptions tenantOptions, bool isDevelopment)
    {
        var tenantUser = await userManager.FindByEmailAsync(tenantOptions.Email);
        if (tenantUser is null)
        {
            // Demo tenant accounts are optional: they are only created when a password is configured.
            if (string.IsNullOrWhiteSpace(tenantOptions.Password))
            {
                return;
            }

            RefusePublishedPassword(tenantOptions, isDevelopment);
            tenantUser = new ApplicationUser
            {
                UserName = tenantOptions.Email,
                Email = tenantOptions.Email,
                DisplayName = tenantOptions.DisplayName,
                EmailConfirmed = true,
                TenantId = tenantOptions.TenantId
            };

            var result = await userManager.CreateAsync(tenantUser, tenantOptions.Password);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Unable to seed tenant user: {string.Join(", ", result.Errors.Select(error => error.Description))}");
            }
        }
        else if (tenantUser.TenantId != tenantOptions.TenantId)
        {
            tenantUser.TenantId = tenantOptions.TenantId;
            tenantUser.DisplayName = tenantOptions.DisplayName;
            await userManager.UpdateAsync(tenantUser);
        }

        if (!await userManager.IsInRoleAsync(tenantUser, CmsRoles.PoiTenant))
        {
            await userManager.AddToRoleAsync(tenantUser, CmsRoles.PoiTenant);
        }
    }
}
