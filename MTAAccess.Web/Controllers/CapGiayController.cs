using Microsoft.AspNetCore.Mvc;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Controllers;

/// <summary>M08. Phát vé, xác nhận có mặt và thu vé, báo mất vé, in giấy tranh thủ.</summary>
[QuyenMoDun(MaMoDun.M08)]
public sealed class CapGiayController : MtaController
{
    private readonly IGiayToService _giayTo;

    public CapGiayController(IGiayToService giayTo)
    {
        _giayTo = giayTo;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? tab) => View(await _giayTo.TrangAsync(tab == "comat" ? "comat" : "cap"));

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M08, MucQuyen.CapNhat)]
    public async Task<IActionResult> Cap(string maDk, string? soGiay) => SauKhiXuLy(await _giayTo.CapVeAsync(maDk, soGiay), RedirectToAction(nameof(Index)));

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M08, MucQuyen.CapNhat)]
    public async Task<IActionResult> XacNhanCoMat(string maDk) =>
        SauKhiXuLy(await _giayTo.XacNhanCoMatAsync(maDk), RedirectToAction(nameof(Index), new { tab = "comat" }));

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M08, MucQuyen.CapNhat)]
    public async Task<IActionResult> ThuHoi(int maCap, bool xacNhanChuaRa)
    {
        var kq = await _giayTo.ThuHoiAsync(maCap, xacNhanChuaRa);
        if (kq.CanXacNhan)
        {
            BaoCanhBao(string.Join(" ", kq.CanhBao) + " Nhấn Thu vé và xác nhận để tiếp tục.");
            return RedirectToAction(nameof(Index), new { tab = "comat" });
        }
        return SauKhiXuLy(kq, RedirectToAction(nameof(Index), new { tab = "comat" }));
    }

    [HttpGet]
    [QuyenMoDun(MaMoDun.M08, MucQuyen.CapNhat)]
    public async Task<IActionResult> BaoMat(string id)
    {
        var vm = await _giayTo.FormBaoMatAsync(id);
        return vm == null ? NotFound() : View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M08, MucQuyen.CapNhat)]
    public async Task<IActionResult> BaoMat(BaoMatGiayViewModel vm)
    {
        if (ModelState.IsValid)
        {
            var kq = await _giayTo.BaoMatAsync(vm);
            if (kq.ThanhCong)
            {
                BaoThanhCong(kq.ThongBao);
                return RedirectToAction(nameof(Index), new { tab = "comat" });
            }
            ThemLoi(kq);
        }
        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> InGiayTranhThu(string id)
    {
        var vm = await _giayTo.GiayTranhThuAsync(id);
        return vm == null ? NotFound() : View("~/Views/BanIn/GiayTranhThu.cshtml", vm);
    }
}
