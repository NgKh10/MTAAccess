using Microsoft.AspNetCore.Mvc;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Controllers;

/// <summary>M02. Danh mục đơn vị (bảng don_vi): lớp, đại đội, tiểu đoàn, học viện.</summary>
[QuyenMoDun(MaMoDun.M02)]
public sealed class DonViController : MtaController
{
    private readonly IDanhMucService _danhMuc;

    public DonViController(IDanhMucService danhMuc)
    {
        _danhMuc = danhMuc;
    }

    [HttpGet]
    public async Task<IActionResult> Index() => View(await _danhMuc.DonViAsync());

    [HttpGet]
    [QuyenMoDun(MaMoDun.M02, MucQuyen.CapNhat)]
    public async Task<IActionResult> Them() => View("Form", await _danhMuc.FormDonViAsync(null));

    [HttpGet]
    [QuyenMoDun(MaMoDun.M02, MucQuyen.CapNhat)]
    public async Task<IActionResult> Sua(string id)
    {
        var vm = await _danhMuc.FormDonViAsync(id);
        return vm == null ? NotFound() : View("Form", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M02, MucQuyen.CapNhat)]
    public async Task<IActionResult> Luu(DonViFormViewModel vm)
    {
        if (!Enum.IsDefined(vm.CapDv))
        {
            ModelState.AddModelError(nameof(vm.CapDv), "Cấp đơn vị không hợp lệ.");
        }
        if (ModelState.IsValid)
        {
            var kq = await _danhMuc.LuuDonViAsync(vm);
            if (kq.ThanhCong)
            {
                BaoThanhCong(kq.ThongBao);
                return RedirectToAction(nameof(Index));
            }
            ThemLoi(kq);
        }
        await _danhMuc.NapLuaChonDonViAsync(vm);
        return View("Form", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M02, MucQuyen.CapNhat)]
    public async Task<IActionResult> Xoa(string id) => SauKhiXuLy(await _danhMuc.XoaDonViAsync(id), RedirectToAction(nameof(Index)));
}
