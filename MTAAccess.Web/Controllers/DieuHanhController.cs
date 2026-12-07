using Microsoft.AspNetCore.Mvc;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Controllers;

/// <summary>M13. Hỗ trợ ra quyết định: đối chiếu kế hoạch – thực tế, cảnh báo, đề xuất, tham số quy tắc.</summary>
[QuyenMoDun(MaMoDun.M13)]
public sealed class DieuHanhController : MtaController
{
    private readonly IDieuHanhService _dieuHanh;

    public DieuHanhController(IDieuHanhService dieuHanh)
    {
        _dieuHanh = dieuHanh;
    }

    [HttpGet]
    public async Task<IActionResult> Index() => View(await _dieuHanh.TongQuanAsync());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M13, MucQuyen.CapNhat)]
    public async Task<IActionResult> LuuThamSo(ThamSoFormViewModel vm)
    {
        if (vm.GiaTri.Values.Any(v => v is < 0 or > 1000))
        {
            BaoLoi("Ngưỡng phải là số nguyên từ 0 đến 1000.");
            return RedirectToAction(nameof(Index));
        }
        return SauKhiXuLy(await _dieuHanh.CapNhatThamSoAsync(vm.GiaTri), RedirectToAction(nameof(Index)));
    }
}
