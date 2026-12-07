using Microsoft.AspNetCore.Mvc;
using MTAAccess.Web.Services.Interfaces;

namespace MTAAccess.Web.Controllers;

/// <summary>M08. Tủ vé của đại đội (bảng GIAYRAVAO): định mức theo quân số và năm học, bổ sung vé, vé báo mất.</summary>
[QuyenMoDun(MaMoDun.M08)]
public sealed class GiayRaVaoController : MtaController
{
    private readonly IGiayToService _giayTo;

    public GiayRaVaoController(IGiayToService giayTo)
    {
        _giayTo = giayTo;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? maDv) => View(await _giayTo.KhoAsync(maDv));

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M08, MucQuyen.CapNhat)]
    public async Task<IActionResult> BoSung(string maDv) =>
        SauKhiXuLy(await _giayTo.BoSungVeAsync(maDv), RedirectToAction(nameof(Index), new { maDv }));

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M08, MucQuyen.CapNhat)]
    public async Task<IActionResult> TimThay(string id, string? maDv) =>
        SauKhiXuLy(await _giayTo.TimThayAsync(id), RedirectToAction(nameof(Index), new { maDv }));
}
