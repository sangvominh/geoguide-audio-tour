using GeoGuide.Cms.Data;
using GeoGuide.Cms.Models;
using GeoGuide.Cms.Security;
using GeoGuide.Cms.ViewModels;
using GeoGuide.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GeoGuide.Cms.Controllers.Admin;

[Authorize(Roles = CmsRoles.SystemAdmin)]
public class AdminReviewController(ApplicationDbContext dbContext) : Controller
{
    public async Task<IActionResult> Index()
    {
        // Get Pending POIs
        var pendingPois = await dbContext.Pois
            .Include(p => p.Tenant)
            .Include(p => p.Audios)
            .Where(p => p.ApprovalStatus == PoiApprovalStatus.PendingApproval)
            .OrderBy(p => p.UpdatedAt)
            .ToListAsync();

        // Get recently approved/rejected POIs (e.g. last 10)
        var recentPois = await dbContext.Pois
            .Include(p => p.Tenant)
            .Where(p => p.ApprovalStatus == PoiApprovalStatus.Approved || p.ApprovalStatus == PoiApprovalStatus.Rejected)
            .OrderByDescending(p => p.UpdatedAt)
            .Take(10)
            .ToListAsync();

        var model = new AdminReviewIndexViewModel
        {
            PendingPois = pendingPois.Select(ToPending).ToList(),
            RecentPois = recentPois
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(Guid id)
    {
        var poi = await dbContext.Pois.FirstOrDefaultAsync(p => p.Id == id);
        if (poi is null)
        {
            return NotFound();
        }

        poi.ApprovalStatus = PoiApprovalStatus.Approved;
        poi.IsActive = true;
        poi.ReviewNote = null;
        poi.UpdatedAt = DateTimeOffset.UtcNow;

        await dbContext.SaveChangesAsync();
        TempData["Notice"] = $"Đã duyệt {poi.Name}. App sẽ hiện địa điểm này khi tải dữ liệu lần tới.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(Guid id, string? note)
    {
        var poi = await dbContext.Pois.FirstOrDefaultAsync(p => p.Id == id);
        if (poi is null)
        {
            return NotFound();
        }

        poi.ApprovalStatus = PoiApprovalStatus.Rejected;
        poi.IsActive = false;
        note = note?.Trim();
        poi.ReviewNote = string.IsNullOrEmpty(note) ? null : note[..Math.Min(note.Length, 500)];
        poi.UpdatedAt = DateTimeOffset.UtcNow;

        await dbContext.SaveChangesAsync();
        TempData["Notice"] = $"Đã từ chối {poi.Name}.";

        return RedirectToAction(nameof(Index));
    }

    private static PendingPoi ToPending(Poi poi)
    {
        var narration = Narration.For(new PoiDto
        {
            Name = poi.Name,
            Description = poi.Description,
            Contents = poi.Audios
                .OrderByDescending(a => a.UpdatedAt)
                .Select(a => new PoiContentDto { LanguageCode = a.LanguageCode, Script = a.TtsContent, AudioUrl = a.AudioUrl })
                .ToList()
        }, Languages.Vietnamese);

        return new PendingPoi(poi, narration.Text, poi.Audios.Count > 0);
    }
}
