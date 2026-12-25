using System.Security.Cryptography;
using GeoGuide.Cms.Data;
using GeoGuide.Cms.Models;
using GeoGuide.Cms.Security;
using GeoGuide.Cms.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GeoGuide.Cms.Controllers.Admin;

[Authorize(Roles = CmsRoles.SystemAdmin)]
public class SellersAdminController(
    ApplicationDbContext dbContext,
    UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var now = DateTimeOffset.UtcNow;
        var sellers = await SellerAccounts()
            .OrderBy(u => u.Tenant!.Name)
            .ThenBy(u => u.Email)
            .Select(u => new SellerAccountRow(
                u.Id,
                u.Email!,
                u.DisplayName,
                u.Tenant!.Name,
                dbContext.Pois.Count(p => p.TenantId == u.TenantId),
                dbContext.Pois.Count(p => p.TenantId == u.TenantId && p.IsActive),
                u.LockoutEnd > now))
            .ToListAsync();

        return View(sellers);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Lock(string id, bool hidePlaces)
    {
        var seller = await SellerAccounts().FirstOrDefaultAsync(u => u.Id == id);
        if (seller is null)
        {
            return NotFound();
        }

        if (hidePlaces)
        {
            // Back to the review list, so that the admin can show them again one by one.
            await foreach (var poi in dbContext.Pois.Where(p => p.TenantId == seller.TenantId && p.IsActive).AsAsyncEnumerable())
            {
                poi.IsActive = false;
                poi.ApprovalStatus = PoiApprovalStatus.PendingApproval;
                poi.UpdatedAt = DateTimeOffset.UtcNow;
            }
        }

        seller.LockoutEnabled = true;
        seller.LockoutEnd = DateTimeOffset.MaxValue;
        // Ends the logins that are open now, and saves the changes above together.
        var result = await userManager.UpdateSecurityStampAsync(seller);
        return Finish(result, $"Đã khóa tài khoản {seller.Email}.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Unlock(string id)
    {
        var seller = await SellerAccounts().FirstOrDefaultAsync(u => u.Id == id);
        if (seller is null)
        {
            return NotFound();
        }

        seller.LockoutEnd = null;
        var result = await userManager.UpdateAsync(seller);
        return Finish(result, $"Đã mở khóa tài khoản {seller.Email}.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(string id)
    {
        var seller = await SellerAccounts().FirstOrDefaultAsync(u => u.Id == id);
        if (seller is null)
        {
            return NotFound();
        }

        var password = NewPassword();
        var token = await userManager.GeneratePasswordResetTokenAsync(seller);
        var result = await userManager.ResetPasswordAsync(seller, token, password);
        return Finish(result, $"Mật khẩu mới của {seller.Email}: {password} (hãy gửi cho chủ quán ngay, vì mật khẩu chỉ hiện một lần)");
    }

    /// <summary>Never includes an admin, so an admin cannot be locked out from this page.</summary>
    private IQueryable<ApplicationUser> SellerAccounts()
    {
        var inRole = from userRole in dbContext.UserRoles
                     join role in dbContext.Roles on userRole.RoleId equals role.Id
                     select new { userRole.UserId, role.Name };

        return dbContext.Users.Where(u =>
            inRole.Any(r => r.UserId == u.Id && r.Name == CmsRoles.PoiTenant)
            && !inRole.Any(r => r.UserId == u.Id && r.Name == CmsRoles.SystemAdmin));
    }

    private RedirectToActionResult Finish(IdentityResult result, string notice)
    {
        if (result.Succeeded)
        {
            TempData["Notice"] = notice;
        }
        else
        {
            TempData["Warning"] = "Chưa lưu được vì tài khoản vừa thay đổi. Hãy thử lại.";
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>Leaves out characters that look alike, because people may type it from a message.</summary>
    private static string NewPassword()
    {
        const string lower = "abcdefghjkmnpqrstuvwxyz", upper = "ABCDEFGHJKLMNPQRSTUVWXYZ", digits = "23456789";
        return RandomNumberGenerator.GetString(upper, 4)
            + RandomNumberGenerator.GetString(lower, 5)
            + RandomNumberGenerator.GetString(digits, 4);
    }
}
