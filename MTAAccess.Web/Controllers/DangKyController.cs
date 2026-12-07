using Microsoft.AspNetCore.Mvc;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Controllers;

/// <summary>M04. Thêm, sửa, xóa đơn nháp của lớp; xem chi tiết và quá trình xử lý một đơn.</summary>
public sealed class DangKyController : MtaController
{
    private readonly IDangKyService _dangKy;

    public DangKyController(IDangKyService dangKy)
    {
        _dangKy = dangKy;
    }

    [HttpGet]
    [QuyenMoDun(MaMoDun.M04, MucQuyen.CapNhat)]
    public async Task<IActionResult> Them()
    {
        var vm = await _dangKy.FormAsync(null);
        return vm == null ? NotFound() : View("Form", vm);
    }

    [HttpGet]
    [QuyenMoDun(MaMoDun.M04, MucQuyen.CapNhat)]
    public async Task<IActionResult> Sua(string id)
    {
        var vm = await _dangKy.FormAsync(id);
        return vm == null ? NotFound() : View("Form", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M04, MucQuyen.CapNhat)]
    public async Task<IActionResult> Luu(DangKyFormViewModel vm)
    {
        if (ModelState.IsValid)
        {
            var kq = await _dangKy.LuuAsync(vm);
            if (kq.ThanhCong)
            {
                BaoThanhCong(kq.ThongBao);
                return RedirectToAction("Index", "DanhSachDeNghi");
            }
            if (kq.CanXacNhan)
            {
                vm.CanhBao = kq.CanhBao;
            }
            else
            {
                ThemLoi(kq);
            }
        }
        vm.XacNhanCanhBao = false;
        await _dangKy.NapLuaChonAsync(vm);
        return View("Form", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M04, MucQuyen.CapNhat)]
    public async Task<IActionResult> Xoa(string id)
    {
        var kq = await _dangKy.XoaAsync(id);
        return SauKhiXuLy(kq, RedirectToAction("Index", "DanhSachDeNghi"));
    }

    /// <summary>Chi tiết đăng ký: mọi người dùng đã đăng nhập, dịch vụ kiểm tra phạm vi đơn vị.</summary>
    [HttpGet]
    public async Task<IActionResult> ChiTiet(string id, string? returnUrl)
    {
        var vm = await _dangKy.ChiTietAsync(id);
        if (vm == null)
        {
            return NotFound();
        }
        ViewData["QuayLai"] = !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : null;
        return View(vm);
    }
}
