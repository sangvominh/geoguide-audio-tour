using GeoGuide.Cms.Data;
using GeoGuide.Cms.Models;
using GeoGuide.Cms.Security;
using GeoGuide.Cms.ViewModels;
using GeoGuide.Cms.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace GeoGuide.Cms.Controllers.Seller;

[Route("[controller]")]
public class OwnerPortalController(
    ApplicationDbContext dbContext,
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager) : Controller
{
    /// <summary>Keeps one account from filling the admin's review list.</summary>
    public const int MaxPendingPois = 20;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (!User.Identity?.IsAuthenticated ?? true)
        {
            return View((List<Poi>?)null);
        }

        var user = await userManager.GetUserAsync(User);
        if (user == null || user.TenantId == null || !await userManager.IsInRoleAsync(user, CmsRoles.PoiTenant))
        {
            return View((List<Poi>?)null);
        }

        var pois = await dbContext.Pois
            .Where(p => p.TenantId == user.TenantId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return View(pois);
    }

    [HttpGet("Register")]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost("Register")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting(RequestLimits.Account)]
    public async Task<IActionResult> Register(SellerRegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (await userManager.FindByEmailAsync(model.Email) != null)
        {
            ModelState.AddModelError("Email", "Email này đã được đăng ký.");
            return View(model);
        }

        IdentityResult result;
        try
        {
            result = await dbContext.Database.CreateExecutionStrategy().ExecuteAsync(() => CreateSellerAsync(model));
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // The form was sent twice at the same moment, and the other request created the account.
            result = IdentityResult.Failed(userManager.ErrorDescriber.DuplicateEmail(model.Email));
        }

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        var user = await userManager.FindByEmailAsync(model.Email);
        await signInManager.SignInAsync(user!, isPersistent: false);
        TempData["Notice"] = "Đã tạo tài khoản. Hãy thêm địa điểm đầu tiên của bạn.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<IdentityResult> CreateSellerAsync(SellerRegisterViewModel model)
    {
        // This runs again from the start when the connection drops.
        dbContext.ChangeTracker.Clear();

        var tenant = new PoiTenant
        {
            Id = Guid.NewGuid(),
            Name = model.TenantName,
            Slug = await NewTenantSlugAsync(model.TenantName),
            IsActive = true,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        // Undoes the tenant when the account is refused, so the seller can correct the form and retry.
        await using var transaction = await dbContext.Database.BeginTransactionAsync();
        dbContext.PoiTenants.Add(tenant);
        await dbContext.SaveChangesAsync();

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            DisplayName = model.OwnerDisplayName,
            TenantId = tenant.Id,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, model.Password);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, CmsRoles.PoiTenant);
            await transaction.CommitAsync();
        }

        return result;
    }

    [Authorize(Roles = CmsRoles.PoiTenant)]
    [HttpGet("Pois/Create")]
    public IActionResult CreatePoi()
    {
        return View(new SellerPoiViewModel());
    }

    [Authorize(Roles = CmsRoles.PoiTenant)]
    [HttpPost("Pois/Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePoi(SellerPoiViewModel model)
    {
        ModelState.RequirePosition(model.Latitude, model.Longitude);
        if (!ModelState.IsValid) return View(model);

        var user = await userManager.GetUserAsync(User);
        if (user?.TenantId == null) return Unauthorized();

        if (await dbContext.Pois.CountAsync(p =>
            p.TenantId == user.TenantId && p.ApprovalStatus == PoiApprovalStatus.PendingApproval) >= MaxPendingPois)
        {
            ModelState.AddModelError(string.Empty, $"Bạn đang có {MaxPendingPois} địa điểm chờ duyệt. Hãy đợi quản trị viên duyệt bớt rồi gửi thêm.");
            return View(model);
        }

        var poi = new Poi { Id = Guid.NewGuid(), TenantId = user.TenantId };
        dbContext.Pois.Add(poi);
        return await SubmitForReviewAsync(poi, model);
    }

    [Authorize(Roles = CmsRoles.PoiTenant)]
    [HttpGet("Pois/Edit/{id:guid}")]
    public async Task<IActionResult> EditPoi(Guid id)
    {
        var poi = await FindOwnPoiAsync(id);
        if (poi == null) return NotFound();

        return View(new SellerPoiViewModel
        {
            Name = poi.Name,
            CategoryLabel = poi.CategoryLabel,
            Description = poi.Description,
            Latitude = poi.Latitude,
            Longitude = poi.Longitude,
            ReviewNote = poi.ReviewNote
        });
    }

    [Authorize(Roles = CmsRoles.PoiTenant)]
    [HttpPost("Pois/Edit/{id:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditPoi(Guid id, SellerPoiViewModel model)
    {
        var poi = await FindOwnPoiAsync(id);
        if (poi == null) return NotFound();

        ModelState.RequirePosition(model.Latitude, model.Longitude);
        if (!ModelState.IsValid)
        {
            model.ReviewNote = poi.ReviewNote;
            return View(model);
        }

        return await SubmitForReviewAsync(poi, model);
    }

    private async Task<IActionResult> SubmitForReviewAsync(Poi poi, SellerPoiViewModel model)
    {
        poi.Name = model.Name;
        poi.SetCategory(model.CategoryLabel);
        poi.Description = model.Description;
        poi.Latitude = model.Latitude;
        poi.Longitude = model.Longitude;

        // Visitors only hear what an admin has approved, so every change is reviewed again.
        poi.ApprovalStatus = PoiApprovalStatus.PendingApproval;
        poi.IsActive = false;
        poi.ReviewNote = null;
        poi.UpdatedAt = DateTimeOffset.UtcNow;

        await dbContext.SaveChangesAsync();

        TempData["Notice"] = $"Đã gửi {poi.Name}. App sẽ hiện địa điểm này sau khi quản trị viên duyệt.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<Poi?> FindOwnPoiAsync(Guid id)
    {
        var user = await userManager.GetUserAsync(User);
        return user?.TenantId is { } tenantId
            ? await dbContext.Pois.FirstOrDefaultAsync(p => p.Id == id && p.TenantId == tenantId)
            : null;
    }

    private async Task<string> NewTenantSlugAsync(string name)
    {
        var slug = Slug.From(name);
        return slug.Length > 0 && !await dbContext.PoiTenants.AnyAsync(t => t.Slug == slug)
            ? slug
            : $"{slug}-{Guid.NewGuid().ToString("N")[..8]}".TrimStart('-');
    }
}
