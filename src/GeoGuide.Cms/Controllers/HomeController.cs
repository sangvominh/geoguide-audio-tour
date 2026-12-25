using GeoGuide.Cms.Data;
using GeoGuide.Cms.Models;
using GeoGuide.Cms.Security;
using GeoGuide.Cms.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GeoGuide.Cms.Controllers;

public class HomeController(ApplicationDbContext dbContext) : Controller
{
    [Authorize]
    public async Task<IActionResult> Index()
    {
        if (!User.IsInRole(CmsRoles.SystemAdmin))
        {
            return RedirectToAction("Index", "OwnerPortal");
        }

        var weekAgo = DateTimeOffset.UtcNow.AddDays(-7);

        return View(new DashboardViewModel
        {
            PublishedPois = await dbContext.Pois.CountAsync(p => p.IsActive),
            PendingPois = await dbContext.Pois.CountAsync(p => p.ApprovalStatus == PoiApprovalStatus.PendingApproval),
            ListensThisWeek = await dbContext.PlaybackLogs.CountAsync(l => l.PlayedAt >= weekAgo),
            PoisWithoutContent = await dbContext.Pois
                .Where(p => p.IsActive && !p.Audios.Any())
                .OrderBy(p => p.Name)
                .ToListAsync()
        });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(int? code = null)
    {
        return View(code switch
        {
            404 => new ErrorViewModel("Không tìm thấy trang", "Trang hoặc địa điểm này không còn nữa."),
            400 => new ErrorViewModel("Chưa lưu được", "Trang đã mở quá lâu hoặc dữ liệu không hợp lệ. Hãy mở lại trang rồi thử lần nữa."),
            429 => new ErrorViewModel("Bạn thử quá nhiều lần", "Hãy đợi 5 phút rồi thử lại."),
            _ => new ErrorViewModel("Có lỗi xảy ra", "Hãy thử lại sau ít phút.")
        });
    }
}
