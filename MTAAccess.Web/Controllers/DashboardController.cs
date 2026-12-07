using Microsoft.AspNetCore.Mvc;
using MTAAccess.Web.Services.Interfaces;

namespace MTAAccess.Web.Controllers;

/// <summary>Trang làm việc: công việc cần xử lý theo nhóm quyền của người dùng.</summary>
public sealed class DashboardController : MtaController
{
    private readonly IDashboardService _dashboard;

    public DashboardController(IDashboardService dashboard)
    {
        _dashboard = dashboard;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewData["MoDun"] = MaMoDun.TrangLamViec;
        return View(await _dashboard.TrangLamViecAsync());
    }
}
