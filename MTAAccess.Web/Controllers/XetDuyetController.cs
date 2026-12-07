using Microsoft.AspNetCore.Mvc;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Controllers;

/// <summary>M05. Xét duyệt của Đại đội.</summary>
[QuyenMoDun(MaMoDun.M05)]
public sealed class XetDuyetController : MtaController
{
    private readonly IXetDuyetService _xetDuyet;

    public XetDuyetController(IXetDuyetService xetDuyet)
    {
        _xetDuyet = xetDuyet;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? tab, DateOnly? ngayDi)
    {
        tab = tab is "da" or "ds" ? tab : "cho";
        return View(await _xetDuyet.TrangDaiDoiAsync(tab, ngayDi));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M05, MucQuyen.CapNhat)]
    public async Task<IActionResult> QuyetDinh(QuyetDinhViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            BaoLoi(ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault() ?? "Dữ liệu chưa hợp lệ.");
            return RedirectToAction(nameof(Index));
        }
        var kq = await _xetDuyet.QuyetDinhAsync(vm, CapDonVi.DaiDoi);
        if (kq.CanXacNhan)
        {
            ViewData["CanhBao"] = kq.CanhBao;
            ViewData["Title"] = "Xác nhận duyệt";
            return View("~/Views/Shared/XacNhanQuyetDinh.cshtml", vm);
        }
        return SauKhiXuLy(kq, RedirectToAction(nameof(Index)));
    }

    [HttpGet]
    public async Task<IActionResult> InDanhSach(DateOnly ngayDi) => View("~/Views/BanIn/DanhSach.cshtml", await _xetDuyet.BanInDaiDoiAsync(ngayDi));
}
