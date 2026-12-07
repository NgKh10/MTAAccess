using Microsoft.AspNetCore.Mvc;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Controllers;

/// <summary>M14. Nhật ký hệ thống: chỉ xem, lọc và kiểm tra toàn vẹn chuỗi băm (không có chức năng sửa, xóa).</summary>
[QuyenMoDun(MaMoDun.M14)]
public sealed class NhatKyController : MtaController
{
    private readonly INhatKyService _nhatKy;

    public NhatKyController(INhatKyService nhatKy)
    {
        _nhatKy = nhatKy;
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] NhatKyLocViewModel loc) => View(await _nhatKy.DanhSachAsync(loc));

    [HttpGet]
    public async Task<IActionResult> ChiTiet(long id)
    {
        var nk = await _nhatKy.ChiTietAsync(id);
        return nk == null ? NotFound() : View(nk);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> KiemTra()
    {
        var (soDong, loi) = await _nhatKy.KiemTraToanVenAsync();
        if (loi == null)
        {
            BaoThanhCong($"Đã kiểm tra {soDong} dòng. Chuỗi băm liên tục, không phát hiện chỉnh sửa.");
        }
        else
        {
            BaoLoi($"Chuỗi băm bị đứt tại dòng nhật ký số {loi}. Nhật ký từ dòng này có thể đã bị sửa ngoài chương trình.");
        }
        return RedirectToAction(nameof(Index));
    }
}
