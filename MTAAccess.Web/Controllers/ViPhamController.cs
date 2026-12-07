using Microsoft.AspNetCore.Mvc;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Controllers;

/// <summary>M11. Vi phạm (bảng VIPHAM) và sai lệch giữa kế hoạch được duyệt với thực tế tại cổng.</summary>
[QuyenMoDun(MaMoDun.M11)]
public sealed class ViPhamController : MtaController
{
    private readonly IViPhamService _viPham;

    public ViPhamController(IViPhamService viPham)
    {
        _viPham = viPham;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? tab, [FromQuery] ViPhamLocViewModel loc) => View(await _viPham.TrangAsync(tab, loc));

    [HttpGet]
    [QuyenMoDun(MaMoDun.M11, MucQuyen.CapNhat)]
    public async Task<IActionResult> Them(string? maHv, string? tenViPham, string? returnUrl)
    {
        var vm = await _viPham.FormAsync(maHv, tenViPham);
        vm.QuayLai = !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : null;
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M11, MucQuyen.CapNhat)]
    public async Task<IActionResult> Them(ViPhamFormViewModel vm)
    {
        if (ModelState.IsValid)
        {
            var kq = await _viPham.GhiAsync(vm);
            if (kq.ThanhCong)
            {
                BaoThanhCong(kq.ThongBao);
                return VeTrang(vm.QuayLai, nameof(Index), null, new { tab = "vp" });
            }
            ThemLoi(kq);
        }
        await _viPham.NapLuaChonAsync(vm);
        return View(vm);
    }
}
