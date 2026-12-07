using Microsoft.AspNetCore.Mvc;
using MTAAccess.Web.Authorization;
using MTAAccess.Web.Services.Interfaces;

namespace MTAAccess.Web.ViewComponents;

public sealed record MucMenu(MoDun MoDun, bool DangChon, int SoLuong, bool BatDauNhom);

/// <summary>Thanh menu bên trái: chỉ hiện mô đun người dùng được xem (quyền vẫn được kiểm tra lại ở máy chủ).</summary>
public sealed class SidebarMenuViewComponent : ViewComponent
{
    private readonly IPhanQuyenService _quyen;
    private readonly IDashboardService _dashboard;

    public SidebarMenuViewComponent(IPhanQuyenService quyen, IDashboardService dashboard)
    {
        _quyen = quyen;
        _dashboard = dashboard;
    }

    public async Task<IViewComponentResult> InvokeAsync(string? moDunHienTai)
    {
        var dem = await _dashboard.DemTrenMenuAsync();
        var ds = new List<MucMenu>();
        string? nhomTruoc = null;
        foreach (var m in DanhMucMoDun.TatCa)
        {
            if (!await _quyen.DuocXemAsync(m.Ma))
            {
                continue;
            }
            ds.Add(new MucMenu(m, m.Ma == moDunHienTai, dem.TryGetValue(m.Ma, out var n) ? n : 0, m.Nhom != null && m.Nhom != nhomTruoc));
            nhomTruoc = m.Nhom;
        }
        return View(ds);
    }
}
