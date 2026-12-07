using Microsoft.AspNetCore.Mvc;
using MTAAccess.Web.Services.Interfaces;

namespace MTAAccess.Web.Controllers;

/// <summary>M12. Thống kê, báo cáo (4 mẫu), in và xuất CSV.</summary>
[QuyenMoDun(MaMoDun.M12)]
public sealed class BaoCaoController : MtaController
{
    private readonly IBaoCaoService _baoCao;
    private readonly TimeProvider _clock;

    public BaoCaoController(IBaoCaoService baoCao, TimeProvider clock)
    {
        _baoCao = baoCao;
        _clock = clock;
    }

    private static string Tab(string? tab) => tab is "loai" or "vp" or "giay" ? tab : "dv";

    /// <summary>Khoảng thời gian nhanh: 7 ngày, 30 ngày, tháng này.</summary>
    private (DateOnly?, DateOnly?) Khoang(string? nhanh, DateOnly? tu, DateOnly? den)
    {
        var homNay = DateOnly.FromDateTime(_clock.GetLocalNow().DateTime);
        return nhanh switch
        {
            "7" => (homNay.AddDays(-7), homNay),
            "30" => (homNay.AddDays(-30), homNay),
            "thang" => (new DateOnly(homNay.Year, homNay.Month, 1), homNay),
            _ => tu.HasValue && den.HasValue && den < tu ? (den, tu) : (tu, den)
        };
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? tab, DateOnly? tuNgay, DateOnly? denNgay, string? nhanh)
    {
        var (tu, den) = Khoang(nhanh, tuNgay, denNgay);
        return View(await _baoCao.LapAsync(Tab(tab), tu, den));
    }

    [HttpGet]
    public async Task<IActionResult> In(string? tab, DateOnly? tuNgay, DateOnly? denNgay) =>
        View("~/Views/BanIn/BaoCao.cshtml", await _baoCao.LapAsync(Tab(tab), tuNgay, denNgay, ghiNhatKyIn: true));

    [HttpGet]
    public async Task<IActionResult> XuatCsv(string? tab, DateOnly? tuNgay, DateOnly? denNgay)
    {
        var (noi, ten) = await _baoCao.XuatCsvAsync(Tab(tab), tuNgay, denNgay);
        return File(noi, "text/csv; charset=utf-8", ten);
    }
}
