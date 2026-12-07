using Microsoft.AspNetCore.Mvc;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Controllers;

/// <summary>M07. Phê duyệt của Chỉ huy Tiểu đoàn và Văn phòng Học viện theo thẩm quyền.</summary>
[QuyenMoDun(MaMoDun.M07)]
public sealed class PheDuyetController : MtaController
{
    private readonly IXetDuyetService _xetDuyet;
    private readonly INguoiDungHienTai _user;

    public PheDuyetController(IXetDuyetService xetDuyet, INguoiDungHienTai user)
    {
        _xetDuyet = xetDuyet;
        _user = user;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? tab) => View(await _xetDuyet.TrangCacCapAsync(tab == "da" ? "da" : "cho"));

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M07, MucQuyen.CapNhat)]
    public async Task<IActionResult> QuyetDinh(QuyetDinhViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            BaoLoi(ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault() ?? "Dữ liệu chưa hợp lệ.");
            return RedirectToAction(nameof(Index));
        }
        if (_user.CapDuyet is not (CapDonVi.TieuDoan or CapDonVi.HocVien))
        {
            return Forbid();
        }
        return SauKhiXuLy(await _xetDuyet.QuyetDinhAsync(vm, _user.CapDuyet.Value), RedirectToAction(nameof(Index)));
    }
}
