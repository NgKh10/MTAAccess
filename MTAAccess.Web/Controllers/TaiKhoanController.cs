using Microsoft.AspNetCore.Mvc;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Controllers;

/// <summary>M01. Quản lý tài khoản (bảng NGUOIDUNG, mỗi đơn vị một tài khoản dùng chung, ASP.NET Core Identity).</summary>
[QuyenMoDun(MaMoDun.M01)]
public sealed class TaiKhoanController : MtaController
{
    private readonly ITaiKhoanService _taiKhoan;

    public TaiKhoanController(ITaiKhoanService taiKhoan)
    {
        _taiKhoan = taiKhoan;
    }

    [HttpGet]
    public async Task<IActionResult> Index() => View(await _taiKhoan.DanhSachAsync());

    [HttpGet]
    [QuyenMoDun(MaMoDun.M01, MucQuyen.CapNhat)]
    public async Task<IActionResult> Them() => View("Form", await _taiKhoan.FormAsync(null));

    [HttpGet]
    [QuyenMoDun(MaMoDun.M01, MucQuyen.CapNhat)]
    public async Task<IActionResult> Sua(int id)
    {
        var vm = await _taiKhoan.FormAsync(id);
        return vm == null ? NotFound() : View("Form", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M01, MucQuyen.CapNhat)]
    public async Task<IActionResult> Luu(TaiKhoanFormViewModel vm)
    {
        if (!vm.LaSua && string.IsNullOrEmpty(vm.MatKhau))
        {
            ModelState.AddModelError(nameof(vm.MatKhau), "Chưa nhập mật khẩu ban đầu.");
        }
        if (ModelState.IsValid)
        {
            var kq = await _taiKhoan.LuuAsync(vm);
            if (kq.ThanhCong)
            {
                BaoThanhCong(kq.ThongBao);
                return RedirectToAction(nameof(Index));
            }
            ThemLoi(kq);
        }
        vm.MatKhau = null;
        await _taiKhoan.NapLuaChonAsync(vm);
        return View("Form", vm);
    }

    [HttpGet]
    [QuyenMoDun(MaMoDun.M01, MucQuyen.CapNhat)]
    public async Task<IActionResult> DatLaiMatKhau(int id)
    {
        var vm = await _taiKhoan.DatLaiMatKhauFormAsync(id);
        return vm == null ? NotFound() : View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M01, MucQuyen.CapNhat)]
    public async Task<IActionResult> DatLaiMatKhau(DatLaiMatKhauViewModel vm)
    {
        if (ModelState.IsValid)
        {
            var kq = await _taiKhoan.DatLaiMatKhauAsync(vm);
            if (kq.ThanhCong)
            {
                BaoThanhCong(kq.ThongBao);
                return RedirectToAction(nameof(Index));
            }
            ThemLoi(kq);
        }
        vm.MatKhauMoi = null;
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M01, MucQuyen.CapNhat)]
    public async Task<IActionResult> Khoa(int id, bool khoa) => SauKhiXuLy(await _taiKhoan.KhoaAsync(id, khoa), RedirectToAction(nameof(Index)));
}
