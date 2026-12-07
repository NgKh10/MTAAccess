using Microsoft.AspNetCore.Mvc;
using MTAAccess.Web.Services.Interfaces;

namespace MTAAccess.Web.Controllers;

/// <summary>M01. Ma trận phân quyền nhóm quyền × mô đun (bảng phan_quyen).</summary>
[QuyenMoDun(MaMoDun.M01)]
public sealed class PhanQuyenController : MtaController
{
    private readonly ITaiKhoanService _taiKhoan;

    public PhanQuyenController(ITaiKhoanService taiKhoan)
    {
        _taiKhoan = taiKhoan;
    }

    [HttpGet]
    public async Task<IActionResult> Index() => View(await _taiKhoan.PhanQuyenAsync());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M01, MucQuyen.CapNhat)]
    public async Task<IActionResult> Luu([FromForm] Dictionary<string, string?> quyen)
    {
        if (quyen.Count > 500 || quyen.Values.Any(v => v is not (null or "" or "X" or "C")))
        {
            return BadRequest();
        }
        return SauKhiXuLy(await _taiKhoan.LuuPhanQuyenAsync(quyen), RedirectToAction(nameof(Index)));
    }
}
