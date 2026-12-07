namespace MTAAccess.Web.Services.Interfaces;

/// <summary>Thông tin tài khoản đơn vị của yêu cầu hiện tại, đọc từ claim của phiên đăng nhập.</summary>
public interface INguoiDungHienTai
{
    bool DaDangNhap { get; }
    /// <summary>NGUOIDUNG.ma_nd (0 nếu chưa đăng nhập).</summary>
    int MaNd { get; }
    string TenDangNhap { get; }
    NhomQuyenMa NhomQuyen { get; }
    string TenNhom { get; }
    /// <summary>NGUOIDUNG.donvi: gốc của phạm vi dữ liệu.</summary>
    string MaDonVi { get; }
    string TenDonVi { get; }
    /// <summary>Dòng LSDANGNHAP của phiên hiện tại, để ghi giờ đăng xuất.</summary>
    long? MaLsdn { get; }
    DateTime? DangNhapLuc { get; }
    /// <summary>Tài khoản của một lớp (lập danh sách đề nghị).</summary>
    bool LaLop { get; }
    /// <summary>Cấp phê duyệt của tài khoản: đại đội 2, tiểu đoàn 3, Học viện 4; còn lại null.</summary>
    CapDonVi? CapDuyet { get; }
}
