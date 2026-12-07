namespace MTAAccess.Web.Services.Interfaces;

/// <summary>Một tỉnh, thành phố lấy từ API (hoặc danh sách dự phòng). Không lưu thành bảng; HOCVIEN lưu lại mã, tên, khu vực.</summary>
public sealed record TinhThanh(string MaTinh, string TenTinh, KhuVuc KhuVuc);

/// <summary>Danh mục tỉnh, thành phố cho biểu mẫu hồ sơ học viên.</summary>
public interface ITinhThanhService
{
    Task<IReadOnlyList<TinhThanh>> DanhSachAsync();
    Task<TinhThanh?> TimAsync(string? maTinh);
}
