using Microsoft.AspNetCore.Mvc;
using MTAAccess.Web.Services.Interfaces;

namespace MTAAccess.Web.Controllers;

/// <summary>M04. Đơn đề nghị ra ngoài của lớp: xem đơn nháp, đơn đã gửi; gửi tất cả đơn nháp lên Đại đội.</summary>
[QuyenMoDun(MaMoDun.M04)]
public sealed class DanhSachDeNghiController : MtaController
{
    private readonly IDangKyService _dangKy;

    public DanhSachDeNghiController(IDangKyService dangKy)
    {
        _dangKy = dangKy;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? maLop, string? tab)
    {
        var vm = await _dangKy.TrangDanhSachAsync(maLop, tab);
        return vm == null ? Forbid() : View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M04, MucQuyen.CapNhat)]
    public async Task<IActionResult> Gui() => SauKhiXuLy(await _dangKy.GuiDanhSachAsync(), RedirectToAction(nameof(Index)));
}
