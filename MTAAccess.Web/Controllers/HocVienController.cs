using Microsoft.AspNetCore.Mvc;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Controllers;

/// <summary>M03. Hồ sơ học viên (bảng hoc_vien) trong phạm vi đơn vị của người dùng.</summary>
[QuyenMoDun(MaMoDun.M03)]
public sealed class HocVienController : MtaController
{
    private readonly INhanSuService _nhanSu;

    public HocVienController(INhanSuService nhanSu)
    {
        _nhanSu = nhanSu;
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] NhanSuLocViewModel loc)
    {
        if (!ModelState.IsValid)
        {
            loc.TuKhoa = null;
        }
        return View(await _nhanSu.HocVienAsync(loc));
    }

    [HttpGet]
    [QuyenMoDun(MaMoDun.M03, MucQuyen.CapNhat)]
    public async Task<IActionResult> Them() => View("Form", await _nhanSu.FormHocVienAsync(null));

    [HttpGet]
    [QuyenMoDun(MaMoDun.M03, MucQuyen.CapNhat)]
    public async Task<IActionResult> Sua(string id)
    {
        var vm = await _nhanSu.FormHocVienAsync(id);
        return vm == null ? NotFound() : View("Form", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M03, MucQuyen.CapNhat)]
    public async Task<IActionResult> Luu(HocVienFormViewModel vm)
    {
        if (ModelState.IsValid)
        {
            var kq = await _nhanSu.LuuHocVienAsync(vm);
            if (kq.ThanhCong)
            {
                BaoThanhCong(kq.ThongBao);
                return RedirectToAction(nameof(Index));
            }
            ThemLoi(kq);
        }
        await _nhanSu.NapLuaChonAsync(vm);
        return View("Form", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M03, MucQuyen.CapNhat)]
    public async Task<IActionResult> Xoa(string id) => SauKhiXuLy(await _nhanSu.XoaHocVienAsync(id), RedirectToAction(nameof(Index)));
}
