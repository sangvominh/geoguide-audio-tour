using GeoGuide.Cms.Data;
using GeoGuide.Cms.Models;
using GeoGuide.Cms.Security;
using GeoGuide.Cms.ViewModels;
using GeoGuide.Cms.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GeoGuide.Cms.Controllers.Admin;

[Authorize(Roles = CmsRoles.SystemAdmin)]
public class AnalyticsAdminController(ApplicationDbContext dbContext) : Controller
{
    public async Task<IActionResult> Index(DateOnly? startDate = null, DateOnly? endDate = null)
    {
        var lastDay = endDate ?? VietnamTime.Today;
        var firstDay = startDate ?? lastDay.AddDays(-30);
        if (firstDay > lastDay)
        {
            (firstDay, lastDay) = (lastDay, firstDay);
        }

        // Dates outside this range cannot be converted between time zones.
        firstDay = Clamp(firstDay);
        lastDay = Clamp(lastDay);

        var start = VietnamTime.StartOfDay(firstDay);
        var end = VietnamTime.StartOfDay(lastDay.AddDays(1));

        var query = dbContext.PlaybackLogs
            .Where(log => log.PlayedAt >= start && log.PlayedAt < end);

        var totalUsers = await query
            .Select(log => log.DeviceId)
            .Distinct()
            .CountAsync();

        var totalListens = await query.CountAsync();

        var averageDurationSeconds = await query.AnyAsync()
            ? (int)Math.Round(await query.AverageAsync(log => log.DurationSeconds))
            : 0;

        var topPoiStats = await query
            .GroupBy(log => log.PoiId)
            .Select(group => new
            {
                PoiId = group.Key,
                ListenCount = group.Count(),
                AverageDurationSeconds = (int)Math.Round(group.Average(x => x.DurationSeconds))
            })
            .OrderByDescending(row => row.ListenCount)
            .Take(10)
            .ToListAsync();

        var poiIds = topPoiStats
            .Select(row => row.PoiId)
            .ToList();

        var poiLookup = await dbContext.Pois
            .IgnoreQueryFilters()
            .Where(poi => poiIds.Contains(poi.Id))
            .Select(poi => new { poi.Id, poi.Name })
            .ToDictionaryAsync(poi => poi.Id);

        var topPois = topPoiStats
            .Select(row => new AnalyticsTopPoiRow
            {
                PoiId = row.PoiId,
                Name = poiLookup.TryGetValue(row.PoiId, out var poi) ? poi.Name : "Địa điểm đã xóa",
                ListenCount = row.ListenCount,
                AverageDurationSeconds = row.AverageDurationSeconds
            })
            .OrderByDescending(row => row.ListenCount)
            .ThenBy(row => row.Name)
            .ToList();

        var vm = new AnalyticsDashboardViewModel
        {
            StartDateInput = firstDay.ToString("yyyy-MM-dd"),
            EndDateInput = lastDay.ToString("yyyy-MM-dd"),
            TotalUsers = totalUsers,
            TotalListens = totalListens,
            AverageDurationSeconds = averageDurationSeconds,
            TopPois = topPois
        };

        return View(vm);
    }

    private static DateOnly Clamp(DateOnly day)
    {
        DateOnly first = new(2000, 1, 1), last = new(2100, 1, 1);
        return day < first ? first : day > last ? last : day;
    }
}
