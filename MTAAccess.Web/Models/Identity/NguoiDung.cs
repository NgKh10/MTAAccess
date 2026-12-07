using Microsoft.AspNetCore.Identity;

namespace MTAAccess.Web.Models.Identity;

/// <summary>
/// Bảng NGUOIDUNG: mỗi đơn vị một tài khoản dùng chung, đồng thời là người dùng của ASP.NET Core Identity.
/// Cột theo ERD: Id → ma_nd; UserName → tendangnhap; PasswordHash → matkhau (lưu chuỗi băm PBKDF2 của Identity, không lưu mật khẩu rõ);
/// TenNd → ten_nd; CapBac → capbac; ChucVu → chucvu; MaDv → donvi; TinhTrang → tinhtrang (1 hoạt động, 0 khóa).
/// Cột bổ sung: ma_nhom (khóa ngoại tới NHOMND, ứng với đường nối NHOMND – NGUOIDUNG trên ERD) và các cột kỹ thuật
/// Identity bắt buộc phải có: tendangnhap_chuanhoa, tem_baomat, tem_dongbo, so_lan_sai, khoa_den, cho_phep_khoa.
/// </summary>
public class NguoiDung : IdentityUser<int>
{
    public NguoiDung()
    {
        SecurityStamp = Guid.NewGuid().ToString("N");
    }

    /// <summary>ten_nd: tên hiển thị (chỉ huy hoặc cán bộ phụ trách tài khoản).</summary>
    public string TenNd { get; set; } = string.Empty;
    /// <summary>capbac (chữ, không phải khóa ngoại).</summary>
    public string? CapBac { get; set; }
    /// <summary>chucvu (chữ, không phải khóa ngoại).</summary>
    public string? ChucVu { get; set; }
    /// <summary>donvi: đơn vị của tài khoản, gốc của phạm vi dữ liệu.</summary>
    public string MaDv { get; set; } = string.Empty;
    /// <summary>tinhtrang: 1 đang hoạt động, 0 bị khóa.</summary>
    public byte TinhTrang { get; set; } = 1;
    /// <summary>ma_nhom.</summary>
    public byte NhomQuyen { get; set; }

    public NhomQuyen? Nhom { get; set; }
    public DonVi? DonVi { get; set; }

    public bool DangBiKhoa(DateTimeOffset now) => TinhTrang == 0 || (LockoutEnd.HasValue && LockoutEnd.Value > now);
    public bool KhoaVinhVien => TinhTrang == 0;
}
