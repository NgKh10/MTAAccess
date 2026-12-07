using Microsoft.AspNetCore.Mvc;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Controllers;

/// <summary>M10. Lịch sử ra vào: tìm kiếm, lọc, phân trang, xuất CSV, hồ sơ học viên, tra cứu nhanh.</summary>
public sealed class LichSuController : MtaController
{
    private readonly ILichSuService _lichSu;

    public LichSuController(ILichSuService lichSu)
    {
        _lichSu = lichSu;
    }

    [HttpGet]
    [QuyenMoDun(MaMoDun.M10)]
    public async Task<IActionResult> Index([FromQuery] LichSuLocViewModel loc)
    {
        if (!ModelState.IsValid)
        {
            loc.TuKhoa = null;
        }
        if (loc.TuNgay.HasValue && loc.DenNgay.HasValue && loc.DenNgay < loc.TuNgay)
        {
            (loc.TuNgay, loc.DenNgay) = (loc.DenNgay, loc.TuNgay);
        }
        return View(await _lichSu.TimKiemAsync(loc));
    }

    [HttpGet]
    [QuyenMoDun(MaMoDun.M10)]
    public async Task<IActionResult> XuatCsv([FromQuery] LichSuLocViewModel loc) =>
        File(await _lichSu.XuatCsvAsync(loc), "text/csv; charset=utf-8", "lich_su_ra_vao.csv");

    [HttpGet]
    [QuyenMoDun(MaMoDun.M10)]
    public async Task<IActionResult> TraCuu(string? tuKhoa)
    {
        var vm = await _lichSu.TraCuuAsync(tuKhoa?.Trim() is { Length: <= 60 } t ? t : null);
        if (vm.KetQua.Count == 1)
        {
            return RedirectToAction(nameof(HoSo), new { maHv = vm.KetQua[0].MaHv });
        }
        return View(vm);
    }

    /// <summary>Hồ sơ ra vào của học viên: dịch vụ chỉ trả dữ liệu thuộc phạm vi người dùng.</summary>
    [HttpGet]
    public async Task<IActionResult> HoSo(string maHv)
    {
        var vm = await _lichSu.HoSoHocVienAsync(maHv);
        if (vm == null)
        {
            return NotFound();
        }
        ViewData["MoDun"] = MaMoDun.M10;
        return View(vm);
    }
}
