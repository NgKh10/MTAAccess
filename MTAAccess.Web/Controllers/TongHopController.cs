using Microsoft.AspNetCore.Mvc;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Controllers;

/// <summary>M06. Tổng hợp của Tiểu đoàn (tranh thủ, thi ngoại ngữ, theo dõi các đại đội).</summary>
[QuyenMoDun(MaMoDun.M06)]
public sealed class TongHopController : MtaController
{
    private readonly ITongHopService _tongHop;

    public TongHopController(ITongHopService tongHop)
    {
        _tongHop = tongHop;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? tab, DateOnly? tuNgay, DateOnly? denNgay)
    {
        tab = tab is "nn" or "dd" ? tab : "tt";
        if (tuNgay.HasValue && denNgay.HasValue && denNgay < tuNgay)
        {
            BaoCanhBao("Ngày kết thúc phải sau ngày bắt đầu.");
            denNgay = tuNgay;
        }
        return View(await _tongHop.TrangAsync(tab, tuNgay, denNgay));
    }

    [HttpGet]
    public async Task<IActionResult> InDanhSach(string tab) => View("~/Views/BanIn/DanhSach.cshtml", await _tongHop.BanInAsync(tab == "nn" ? "nn" : "tt"));

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M06, MucQuyen.CapNhat)]
    public async Task<IActionResult> LapCongVan(LapCongVanViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            BaoLoi(ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault() ?? "Dữ liệu chưa hợp lệ.");
            return RedirectToAction(nameof(Index), new { tab = "nn" });
        }
        return SauKhiXuLy(await _tongHop.LapCongVanAsync(vm), RedirectToAction(nameof(Index), new { tab = "nn" }));
    }

    [HttpGet]
    public async Task<IActionResult> InCongVan(string so)
    {
        var vm = await _tongHop.CongVanAsync(so ?? string.Empty);
        return vm == null ? NotFound() : View("~/Views/BanIn/DanhSach.cshtml", vm);
    }

    [HttpGet]
    public async Task<IActionResult> InDon(string id)
    {
        var vm = await _tongHop.DonNgoaiNguAsync(id);
        return vm == null ? NotFound() : View("~/Views/BanIn/DonNgoaiNgu.cshtml", vm);
    }
}
