using System.Security.Claims;
using GeoGuide.Cms.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace GeoGuide.Cms.Security;

/// <summary>Keeps the user's name in the login cookie, so that pages, including the error page, need no query for it.</summary>
public sealed class DisplayNameClaims(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager,
    IOptions<IdentityOptions> options)
    : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>(userManager, roleManager, options)
{
    public const string ClaimType = "display_name";

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        identity.AddClaim(new Claim(ClaimType, user.DisplayName));
        return identity;
    }
}
