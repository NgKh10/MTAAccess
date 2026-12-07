using Microsoft.AspNetCore.Mvc;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Controllers;

/// <summary>M09. Kết quả ra vào tại cổng: kiểm tra giấy, ghi lượt ra/vào (bảng luot_ra_vao).</summary>
[QuyenMoDun(MaMoDun.M09)]
public sealed class LuotRaVaoController : MtaController
{
    private readonly IRaVaoService _raVao;

    public LuotRaVaoController(IRaVaoService raVao)
    {
        _raVao = raVao;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? ma)
    {
        if (ma != null && ma.Length > 30)
        {
            ma = ma[..30];
        }
        return View(await _raVao.TrangAsync(ma));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M09, MucQuyen.CapNhat)]
    public async Task<IActionResult> Ghi(GhiLuotViewModel vm)
    {
        if (!ModelState.IsValid || !Enum.IsDefined(vm.Huong))
        {
            BaoLoi("Dữ liệu ghi lượt không hợp lệ.");
            return RedirectToAction(nameof(Index));
        }
        var kq = await _raVao.GhiLuotAsync(vm);
        if (kq.ThanhCong && kq.CanhBao.Count > 0)
        {
            BaoCanhBao(kq.ThongBao + " " + string.Join(" ", kq.CanhBao));
            return RedirectToAction(nameof(Index));
        }
        return SauKhiXuLy(kq, RedirectToAction(nameof(Index), kq.ThanhCong ? null : new { ma = vm.Ma }));
    }
}
