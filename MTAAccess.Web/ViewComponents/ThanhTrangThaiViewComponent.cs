using Microsoft.AspNetCore.Mvc;
using MTAAccess.Web.Extensions;
using MTAAccess.Web.Services.Interfaces;

namespace MTAAccess.Web.ViewComponents;

public sealed record ThanhTrangThaiModel(string TenDangNhap, string TenNhom, DateTime? DangNhapLuc, string CheDoDuLieu, string? GhiChu);

/// <summary>Thanh trạng thái cuối trang (tài khoản, nhóm quyền, thời điểm đăng nhập, chế độ dữ liệu).</summary>
public sealed class ThanhTrangThaiViewComponent : ViewComponent
{
    private readonly INguoiDungHienTai _user;
    private readonly TrangThaiDuLieu _duLieu;

    public ThanhTrangThaiViewComponent(INguoiDungHienTai user, TrangThaiDuLieu duLieu)
    {
        _user = user;
        _duLieu = duLieu;
    }

    public IViewComponentResult Invoke() => View(new ThanhTrangThaiModel(_user.TenDangNhap, _user.TenNhom, _user.DangNhapLuc,
        _duLieu.LaDemo ? "chế độ Demo (SQLite cục bộ, dữ liệu giả lập)" : "SQL Server", _duLieu.GhiChu));
}
