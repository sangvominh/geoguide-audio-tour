using GeoGuide.Cms.Data;
using GeoGuide.Cms.Models;
using GeoGuide.Cms.Security;
using GeoGuide.Cms.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GeoGuide.Cms.Controllers.Admin;

[Authorize(Roles = CmsRoles.SystemAdmin)]
public class ToursAdminController(ApplicationDbContext dbContext) : Controller
{
    public async Task<IActionResult> Index()
    {
        var tours = await dbContext.Tours
            .Include(t => t.PoiMappings.OrderBy(m => m.OrderIndex))
            .ThenInclude(m => m.Poi)
            .OrderBy(t => t.Name)
            .ToListAsync();

        return View(tours);
    }

    public async Task<IActionResult> Create() => await FormAsync(new TourFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TourFormViewModel input)
    {
        var tour = new Tour { Id = Guid.NewGuid() };
        dbContext.Tours.Add(tour);
        return await SaveAsync(input, tour);
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var tour = await FindAsync(id);
        return tour is null
            ? NotFound()
            : await FormAsync(new TourFormViewModel
            {
                Name = tour.Name,
                Description = tour.Description,
                IsActive = tour.IsActive,
                StopIds = tour.PoiMappings.OrderBy(m => m.OrderIndex).Select(m => m.PoiId).ToList()
            });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, TourFormViewModel input)
    {
        var tour = await FindAsync(id);
        return tour is null ? NotFound() : await SaveAsync(input, tour);
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var tour = await dbContext.Tours.FirstOrDefaultAsync(t => t.Id == id);
        return tour is null ? NotFound() : View(tour);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var tour = await dbContext.Tours.FirstOrDefaultAsync(t => t.Id == id);
        if (tour is null)
        {
            return NotFound();
        }

        tour.IsDeleted = true;
        tour.IsActive = false;
        tour.UpdatedAt = DateTimeOffset.UtcNow;
        await dbContext.SaveChangesAsync();
        TempData["Notice"] = $"Đã xóa tour {tour.Name}.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<Tour?> FindAsync(Guid id) =>
        await dbContext.Tours.Include(t => t.PoiMappings).FirstOrDefaultAsync(t => t.Id == id);

    private async Task<IActionResult> FormAsync(TourFormViewModel form)
    {
        form.Places = await dbContext.Pois
            .OrderBy(p => p.Name)
            .Select(p => new TourPlace(p.Id, p.Name, p.Latitude, p.Longitude, p.IsActive))
            .ToListAsync();
        return View(form);
    }

    private async Task<IActionResult> SaveAsync(TourFormViewModel input, Tour tour)
    {
        // A place may have been deleted while the form was open.
        var existing = await dbContext.Pois
            .Where(p => input.StopIds.Contains(p.Id))
            .Select(p => new { p.Id, p.IsActive })
            .ToDictionaryAsync(p => p.Id, p => p.IsActive);
        input.StopIds = input.StopIds.Distinct().Where(existing.ContainsKey).ToList();

        if (input.IsActive && existing.Values.Count(isActive => isActive) < TourFormViewModel.MinimumStops)
        {
            ModelState.AddModelError(
                nameof(input.StopIds),
                $"Tour hiện trên app cần ít nhất {TourFormViewModel.MinimumStops} địa điểm đang hiện. Hãy thêm địa điểm, hoặc bỏ chọn \"Hiện trên app\".");
        }

        if (!ModelState.IsValid)
        {
            return await FormAsync(input);
        }

        tour.Name = input.Name;
        tour.Description = input.Description ?? string.Empty;
        tour.IsActive = input.IsActive;
        tour.UpdatedAt = DateTimeOffset.UtcNow;
        SetStops(tour, input.StopIds);

        await dbContext.SaveChangesAsync();
        TempData["Notice"] = $"Đã lưu tour {tour.Name}.";
        return RedirectToAction(nameof(Index));
    }

    private static void SetStops(Tour tour, IReadOnlyList<Guid> poiIds)
    {
        foreach (var removed in tour.PoiMappings.Where(m => !poiIds.Contains(m.PoiId)).ToList())
        {
            tour.PoiMappings.Remove(removed);
        }

        for (var i = 0; i < poiIds.Count; i++)
        {
            var stop = tour.PoiMappings.FirstOrDefault(m => m.PoiId == poiIds[i]);
            if (stop is null)
            {
                stop = new TourPoiMapping { TourId = tour.Id, PoiId = poiIds[i] };
                tour.PoiMappings.Add(stop);
            }

            stop.OrderIndex = i + 1;
        }
    }
}
