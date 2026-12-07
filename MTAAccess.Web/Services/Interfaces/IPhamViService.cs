using MTAAccess.Web.Models.NghiepVu;

namespace MTAAccess.Web.Services.Interfaces;

/// <summary>Kiểm soát phạm vi dữ liệu: mỗi người chỉ thấy và xử lý dữ liệu thuộc đơn vị mình quản lý.</summary>
public interface IPhamViService
{
    Task<CayDonVi> CayAsync();
    /// <summary>Các lớp người dùng hiện tại được quản lý.</summary>
    Task<IReadOnlyList<string>> LopCuaToiAsync();
    Task<bool> TrongPhamViAsync(string? maDv);
    /// <summary>Tên hiển thị của các tài khoản đơn vị (ma_tk → "Tên đơn vị (tên đăng nhập)"), dùng cho quá trình xử lý.</summary>
    Task<IReadOnlyDictionary<int, string>> TenTaiKhoanAsync();
    void XoaBoNhoDem();
}
