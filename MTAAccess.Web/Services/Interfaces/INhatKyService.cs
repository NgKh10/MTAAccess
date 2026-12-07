using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Services.Interfaces;

/// <summary>M14. Nhật ký hoạt động (NHATKYHD) và lịch sử đăng nhập (LSDANGNHAP): chỉ thêm, không sửa, không xóa; có chuỗi băm để phát hiện chỉnh sửa ngoài chương trình.</summary>
public interface INhatKyService
{
    /// <summary>Thêm một dòng nhật ký vào ngữ cảnh hiện tại; được ghi cùng giao dịch với thay đổi nghiệp vụ khi gọi SaveChanges.
    /// Không bao giờ truyền mật khẩu hoặc mã băm mật khẩu vào giá trị cũ/mới.</summary>
    void Ghi(string hanhDong, string bang, object? khoa, object? giaTriCu = null, object? giaTriMoi = null, string? lyDo = null, int? maTk = null);
    Task GhiNgayAsync(string hanhDong, string bang, object? khoa, object? giaTriCu = null, object? giaTriMoi = null, string? lyDo = null, int? maTk = null);
    Task<NhatKyIndexViewModel> DanhSachAsync(NhatKyLocViewModel loc);
    Task<NhatKy?> ChiTietAsync(long maNk);
    /// <summary>Kiểm tra chuỗi băm; trả về mã dòng đầu tiên bị đứt hoặc null nếu toàn vẹn.</summary>
    Task<(int SoDong, long? DongLoi)> KiemTraToanVenAsync();
}
