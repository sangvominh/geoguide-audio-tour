using GeoGuide.Cms.Data;
using GeoGuide.Cms.Models;
using GeoGuide.Cms.Security;
using GeoGuide.Cms.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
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
            Contents = contents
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

        ValidateContent(content, ModelState);
        if (!ModelState.IsValid)
        {
            ViewBag.PoiName = poi.Name;
            ViewBag.PoiId = poi.Id;
            return View(content);
        }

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

        ValidateContent(content, ModelState);
        if (!ModelState.IsValid)
        {
            ViewBag.PoiName = poi.Name;
            ViewBag.PoiId = poi.Id;
            return View(content);
        }

        existing.LanguageCode = content.LanguageCode;
        existing.ContentType = content.ContentType;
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

    private static void ValidateContent(PoiAudio content, ModelStateDictionary modelState)
    {
        if (content.ContentType == PoiContentType.AudioFile
            && string.IsNullOrWhiteSpace(content.AudioUrl))
        {
            modelState.AddModelError(nameof(PoiAudio.AudioUrl), "Khi chọn File audio, bạn phải nhập đường dẫn audio.");
        }

        if (content.ContentType == PoiContentType.TtsScript && string.IsNullOrWhiteSpace(content.TtsContent))
        {
            modelState.AddModelError(nameof(PoiAudio.TtsContent), "Khi chọn TTS, bạn phải nhập nội dung văn bản để đọc.");
        }
    }

    private Task<Poi?> FindPoiAsync(Guid poiId) => dbContext.Pois.FirstOrDefaultAsync(p => p.Id == poiId);
}
