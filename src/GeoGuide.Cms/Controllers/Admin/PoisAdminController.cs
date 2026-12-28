using GeoGuide.Cms.Data;
using GeoGuide.Cms.Models;
using GeoGuide.Cms.Security;
using GeoGuide.Cms.ViewModels;
using GeoGuide.Cms.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GeoGuide.Cms.Controllers.Admin;

[Authorize(Roles = CmsRoles.SystemAdmin)]
public class PoisAdminController(ApplicationDbContext dbContext) : Controller
{
    public async Task<IActionResult> Index(Guid? tenantId = null)
    {
        var pois = await dbContext.Pois
            .Include(p => p.Tenant)
            .Where(p => tenantId == null || p.TenantId == tenantId)
            .OrderBy(p => p.Priority)
            .ThenBy(p => p.Name)
            .ToListAsync();

        return View(new PoisAdminIndexViewModel
        {
            Pois = pois,
            TenantOptions = await GetTenantOptionsAsync(tenantId)
        });
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.TenantOptions = await GetTenantOptionsAsync(null);
        return View(new Poi());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Poi input, string? sourceLines)
    {
        input.Sources = ModelState.ParseSources(sourceLines);
        ModelState.RequirePosition(input.Latitude, input.Longitude);
        if (!ModelState.IsValid)
        {
            ViewBag.TenantOptions = await GetTenantOptionsAsync(input.TenantId);
            return View(input);
        }

        var poi = new Poi { Id = Guid.NewGuid(), ApprovalStatus = PoiApprovalStatus.Approved };
        CopyInput(input, poi);
        dbContext.Pois.Add(poi);
        await dbContext.SaveChangesAsync();

        // Next, the admin writes what the phone will read.
        return RedirectToAction("Index", "PoiContentsAdmin", new { poiId = poi.Id });
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var poi = await dbContext.Pois.FirstOrDefaultAsync(p => p.Id == id);
        if (poi is null)
        {
            return NotFound();
        }

        ViewBag.TenantOptions = await GetTenantOptionsAsync(poi.TenantId);
        return View(poi);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, Poi input, string? sourceLines)
    {
        input.Sources = ModelState.ParseSources(sourceLines);
        ModelState.RequirePosition(input.Latitude, input.Longitude);
        if (!ModelState.IsValid)
        {
            ViewBag.TenantOptions = await GetTenantOptionsAsync(input.TenantId);
            return View(input);
        }

        var poi = await dbContext.Pois.FirstOrDefaultAsync(p => p.Id == id);
        if (poi is null)
        {
            return NotFound();
        }

        CopyInput(input, poi);
        if (poi.IsActive)
        {
            // Showing a place in the app is the same decision as approving it.
            poi.ApprovalStatus = PoiApprovalStatus.Approved;
            poi.ReviewNote = null;
        }

        await dbContext.SaveChangesAsync();
        TempData["Notice"] = $"Đã lưu {poi.Name}.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var poi = await dbContext.Pois.FirstOrDefaultAsync(p => p.Id == id);
        return poi is null ? NotFound() : View(poi);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var poi = await dbContext.Pois.FirstOrDefaultAsync(p => p.Id == id);
        if (poi is null)
        {
            return NotFound();
        }

        poi.IsDeleted = true;
        poi.IsActive = false;
        poi.UpdatedAt = DateTimeOffset.UtcNow;
        await dbContext.SaveChangesAsync();
        TempData["Notice"] = $"Đã xóa {poi.Name}.";

        return RedirectToAction(nameof(Index));
    }

    private static void CopyInput(Poi input, Poi poi)
    {
        poi.TenantId = input.TenantId;
        poi.Name = input.Name;
        poi.Description = input.Description;
        poi.Latitude = input.Latitude;
        poi.Longitude = input.Longitude;
        poi.TriggerRadiusMeters = input.TriggerRadiusMeters;
        poi.CooldownMinutes = input.CooldownMinutes;
        poi.Priority = input.Priority;
        poi.SetCategory(input.CategoryLabel);
        poi.IsActive = input.IsActive;
        poi.Sources = input.Sources;
        poi.UpdatedAt = DateTimeOffset.UtcNow;
    }

    private async Task<SelectList> GetTenantOptionsAsync(Guid? selected)
    {
        var tenants = await dbContext.PoiTenants.OrderBy(t => t.Name).ToListAsync();
        return new SelectList(tenants, nameof(PoiTenant.Id), nameof(PoiTenant.Name), selected);
    }
}
