using GeoGuide.Cms.Data;
using GeoGuide.Cms.Models;
using GeoGuide.Cms.Security;
using GeoGuide.Cms.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GeoGuide.Cms.Controllers.Admin;

[Authorize(Roles = CmsRoles.SystemAdmin)]
public class PoiContentsAdminController(ApplicationDbContext dbContext) : Controller
{
    public async Task<IActionResult> Index(Guid poiId)
    {
        var poi = await FindPoiAsync(poiId);
        if (poi is null)
        {
            return NotFound();
        }

        var contents = await dbContext.PoiAudios
            .Where(c => c.PoiId == poiId)
            .OrderBy(c => c.LanguageCode)
            .ThenBy(c => c.ContentType)
            .ToListAsync();

        return View(new PoiContentsAdminIndexViewModel
        {
            Poi = poi,
            Contents = contents,
            Stories = await dbContext.PoiStories.Where(s => s.PoiId == poiId).OrderBy(s => s.OrderIndex).ToListAsync()
        });
    }

    public async Task<IActionResult> Create(Guid poiId)
    {
        var poi = await FindPoiAsync(poiId);
        if (poi is null)
        {
            return NotFound();
        }

        ViewBag.PoiName = poi.Name;
        ViewBag.PoiId = poi.Id;

        return View(new PoiAudio
        {
            PoiId = poi.Id,
            LanguageCode = "vi",
            ContentType = PoiContentType.TtsScript
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PoiAudio content)
    {
        var poi = await FindPoiAsync(content.PoiId);
        if (poi is null)
        {
            return NotFound();
        }

        await ValidateContentAsync(content, poi.Id);
        if (!ModelState.IsValid)
        {
            ViewBag.PoiName = poi.Name;
            ViewBag.PoiId = poi.Id;
            return View(content);
        }

        content.ContentType = TypeOf(content);
        content.Id = Guid.NewGuid();
        content.CreatedAt = DateTimeOffset.UtcNow;
        content.UpdatedAt = DateTimeOffset.UtcNow;
        dbContext.PoiAudios.Add(content);
        await dbContext.SaveChangesAsync();

        return RedirectToAction(nameof(Index), new { poiId = content.PoiId });
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var content = await dbContext.PoiAudios.FirstOrDefaultAsync(c => c.Id == id);
        if (content is null)
        {
            return NotFound();
        }

        var poi = await FindPoiAsync(content.PoiId);
        if (poi is null)
        {
            return NotFound();
        }

        ViewBag.PoiName = poi.Name;
        ViewBag.PoiId = poi.Id;
        return View(content);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, PoiAudio content)
    {
        if (id != content.Id)
        {
            return NotFound();
        }

        var existing = await dbContext.PoiAudios.FirstOrDefaultAsync(c => c.Id == id);
        if (existing is null)
        {
            return NotFound();
        }

        var poi = await FindPoiAsync(existing.PoiId);
        if (poi is null)
        {
            return NotFound();
        }

        await ValidateContentAsync(content, poi.Id);
        if (!ModelState.IsValid)
        {
            ViewBag.PoiName = poi.Name;
            ViewBag.PoiId = poi.Id;
            return View(content);
        }

        existing.LanguageCode = content.LanguageCode;
        existing.ContentType = TypeOf(content);
        existing.AudioUrl = content.AudioUrl;
        existing.TtsContent = content.TtsContent;
        existing.UpdatedAt = DateTimeOffset.UtcNow;

        await dbContext.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { poiId = existing.PoiId });
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var content = await dbContext.PoiAudios.Include(c => c.Poi).FirstOrDefaultAsync(c => c.Id == id);
        if (content is null)
        {
            return NotFound();
        }

        var poi = await FindPoiAsync(content.PoiId);
        if (poi is null)
        {
            return NotFound();
        }

        return View(content);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var content = await dbContext.PoiAudios.FirstOrDefaultAsync(c => c.Id == id);
        if (content is null)
        {
            return NotFound();
        }

        var poi = await FindPoiAsync(content.PoiId);
        if (poi is null)
        {
            return NotFound();
        }

        content.IsDeleted = true;
        content.UpdatedAt = DateTimeOffset.UtcNow;
        await dbContext.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { poiId = content.PoiId });
    }

    private async Task ValidateContentAsync(PoiAudio content, Guid poiId)
    {
        if (string.IsNullOrWhiteSpace(content.TtsContent) && string.IsNullOrWhiteSpace(content.AudioUrl))
        {
            ModelState.AddModelError(nameof(PoiAudio.TtsContent), "Hãy nhập lời thuyết minh.");
        }

        // The phone plays one narration per language, so a second one would never be heard.
        if (await dbContext.PoiAudios.AnyAsync(c =>
            c.PoiId == poiId && c.Id != content.Id && c.LanguageCode == content.LanguageCode))
        {
            ModelState.AddModelError(nameof(PoiAudio.LanguageCode), "Địa điểm này đã có lời thuyết minh bằng ngôn ngữ này. Hãy sửa lời đã có.");
        }
    }

    private static PoiContentType TypeOf(PoiAudio content) =>
        string.IsNullOrWhiteSpace(content.AudioUrl) ? PoiContentType.TtsScript : PoiContentType.AudioFile;

    private Task<Poi?> FindPoiAsync(Guid poiId) => dbContext.Pois.FirstOrDefaultAsync(p => p.Id == poiId);
}
