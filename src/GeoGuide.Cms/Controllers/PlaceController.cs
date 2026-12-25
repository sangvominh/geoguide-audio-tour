using GeoGuide.Cms.Data;
using GeoGuide.Cms.ViewModels;
using GeoGuide.Cms.Web;
using GeoGuide.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GeoGuide.Cms.Controllers;

/// <summary>
/// The page behind a QR code, for visitors who scan it with the normal camera of their phone.
/// It opens the app, or reads the introduction itself when the app is not installed.
/// </summary>
[Route(PlaceLink.WebPath)]
public class PlaceController(ApplicationDbContext dbContext) : Controller
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Index(Guid id, string? lang = null, bool noApp = false)
    {
        var poi = await dbContext.Pois
            .Where(p => p.Id == id && p.IsActive)
            .SelectDto()
            .FirstOrDefaultAsync();
        if (poi is null)
        {
            return NotFound();
        }

        var preferred = lang ?? Request.GetTypedHeaders().AcceptLanguage
            .OrderByDescending(language => language.Quality ?? 1)
            .FirstOrDefault()?.Value.Value;
        var language = Languages.Normalize(preferred) == Languages.Vietnamese ? Languages.Vietnamese : Languages.English;

        return View(new PlacePageViewModel(poi, Narration.For(poi, language), language, noApp));
    }
}
