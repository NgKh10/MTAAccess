using Microsoft.AspNetCore.Mvc;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Controllers;

/// <summary>M02. Các danh mục dùng chung: cấp bậc, chức vụ; xem quy định khung giờ, tỷ lệ vé (cấu hình).</summary>
[QuyenMoDun(MaMoDun.M02)]
public sealed class DanhMucController : MtaController
{
    private static readonly string[] CacTab = ["cap_bac", "chuc_vu", "quy_dinh"];
    private readonly IDanhMucService _danhMuc;

    public DanhMucController(IDanhMucService danhMuc)
    {
        _danhMuc = danhMuc;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? tab) => View(await _danhMuc.TrangAsync(CacTab.Contains(tab) ? tab! : CacTab[0]));

    private IActionResult VeTab(string tab) => RedirectToAction(nameof(Index), new { tab });

    // ----- cấp bậc, chức vụ -----
    [HttpGet]
    [QuyenMoDun(MaMoDun.M02, MucQuyen.CapNhat)]
    public async Task<IActionResult> Ten(string loai, byte? id)
    {
        var vm = await _danhMuc.FormTenAsync(loai, id);
        return vm == null ? NotFound() : View("TenForm", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M02, MucQuyen.CapNhat)]
    public async Task<IActionResult> Ten(DanhMucTenFormViewModel vm)
    {
        if (vm.Loai is not ("cap_bac" or "chuc_vu"))
        {
            return BadRequest();
        }
        if (ModelState.IsValid)
        {
            var kq = await _danhMuc.LuuTenAsync(vm);
            if (kq.ThanhCong)
            {
                BaoThanhCong(kq.ThongBao);
                return VeTab(vm.Loai);
            }
            ThemLoi(kq);
        }
        return View("TenForm", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M02, MucQuyen.CapNhat)]
    public async Task<IActionResult> XoaTen(string loai, byte id)
    {
        if (loai is not ("cap_bac" or "chuc_vu"))
        {
            return BadRequest();
        }
        return SauKhiXuLy(await _danhMuc.XoaTenAsync(loai, id), VeTab(loai));
    }
}
