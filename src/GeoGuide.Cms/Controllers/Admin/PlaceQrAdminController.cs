using GeoGuide.Cms.Data;
using GeoGuide.Cms.Security;
using GeoGuide.Cms.ViewModels;
using GeoGuide.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QRCoder;

namespace GeoGuide.Cms.Controllers.Admin;

/// <summary>Prints the QR codes that are put up at the places.</summary>
[Authorize(Roles = CmsRoles.SystemAdmin)]
public class PlaceQrAdminController(ApplicationDbContext dbContext) : Controller
{
    /// <summary>All places that visitors can hear, or only one.</summary>
    public async Task<IActionResult> Index(Guid? poiId = null)
    {
        var pois = await dbContext.Pois
            .Where(p => p.IsActive && (poiId == null || p.Id == poiId))
            .OrderBy(p => p.Priority)
            .ThenBy(p => p.Name)
            .Select(p => new { p.Id, p.Name })
            .ToListAsync();

        if (poiId is not null && pois.Count == 0)
        {
            return NotFound();
        }

        var cards = pois.Select(poi =>
        {
            var url = $"{Request.Scheme}://{Request.Host}{PlaceLink.PathFor(poi.Id)}";
            return new PlaceQrCard(poi.Name, url, DrawSvg(url));
        }).ToList();

        return View(new PlaceQrViewModel(cards, poiId is not null));
    }

    private static string DrawSvg(string url)
    {
        using var data = QRCodeGenerator.GenerateQrCode(url, QRCodeGenerator.ECCLevel.M);
        using var code = new SvgQRCode(data);
        return code.GetGraphic(10, "#000000", "#ffffff", drawQuietZones: true, SvgQRCode.SizingMode.ViewBoxAttribute);
    }
}
