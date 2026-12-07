using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using MTAAccess.Web.Validators;

namespace MTAAccess.Web.ViewModels;

public sealed class DangNhapViewModel
{
    [Display(Name = "Tên đăng nhập")]
    [Required(ErrorMessage = "Chưa nhập tên đăng nhập.")]
    [StringLength(30)]
    public string? TenDangNhap { get; set; }

    [Display(Name = "Mật khẩu")]
    [Required(ErrorMessage = "Chưa nhập mật khẩu.")]
    [DataType(DataType.Password)]
    [StringLength(100)]
    public string? MatKhau { get; set; }

    public string? ReturnUrl { get; set; }
}

public sealed class DoiMatKhauViewModel
{
    [Display(Name = "Mật khẩu hiện tại")]
    [Required(ErrorMessage = "Chưa nhập mật khẩu hiện tại.")]
    [DataType(DataType.Password)]
    public string? MatKhauCu { get; set; }

    [Display(Name = "Mật khẩu mới")]
    [Required(ErrorMessage = "Chưa nhập mật khẩu mới.")]
    [DataType(DataType.Password)]
    [StringLength(100)]
    [MatKhauManh]
    public string? MatKhauMoi { get; set; }

    [Display(Name = "Nhập lại mật khẩu mới")]
    [Required(ErrorMessage = "Chưa nhập lại mật khẩu mới.")]
    [DataType(DataType.Password)]
    [Compare(nameof(MatKhauMoi), ErrorMessage = "Hai lần nhập mật khẩu mới không khớp.")]
    public string? NhapLai { get; set; }
}

public sealed record DongTaiKhoan(NguoiDung NguoiDung, string DonVi, string TenNhom, bool DangKhoa, DateTime? LanDangNhapCuoi);

/// <summary>M01. Danh sách tài khoản.</summary>
public sealed class TaiKhoanIndexViewModel
{
    public IReadOnlyList<DongTaiKhoan> NguoiDung { get; init; } = Array.Empty<DongTaiKhoan>();
    public int MaTkHienTai { get; init; }
}

public sealed class TaiKhoanFormViewModel
{
    public bool LaSua { get; set; }

    [Display(Name = "Tên đăng nhập")]
    [Required(ErrorMessage = "Chưa nhập tên đăng nhập.")]
    [TenDangNhap]
    public string? TenDangNhap { get; set; }

    public int MaNd { get; set; }

    [Display(Name = "Nhóm quyền")]
    public byte NhomQuyen { get; set; } = (byte)NhomQuyenMa.DaiDoi;

    /// <summary>NGUOIDUNG.donvi: mỗi đơn vị dùng chung một tài khoản; phạm vi dữ liệu theo đơn vị này.</summary>
    [Display(Name = "Đơn vị")]
    [Required(ErrorMessage = "Chưa chọn đơn vị.")]
    public string? MaDv { get; set; }

    [Display(Name = "Mật khẩu ban đầu")]
    [DataType(DataType.Password)]
    [MatKhauManh]
    public string? MatKhau { get; set; }

    public IReadOnlyList<SelectListItem> CacNhom { get; set; } = Array.Empty<SelectListItem>();
    public IReadOnlyList<SelectListItem> CacDonVi { get; set; } = Array.Empty<SelectListItem>();
}

public sealed class DatLaiMatKhauViewModel
{
    public int MaNd { get; set; }
    public string TenDangNhap { get; set; } = string.Empty;

    [Display(Name = "Mật khẩu mới")]
    [Required(ErrorMessage = "Chưa nhập mật khẩu mới.")]
    [DataType(DataType.Password)]
    [MatKhauManh]
    public string? MatKhauMoi { get; set; }
}

/// <summary>M01. Ma trận phân quyền nhóm × mô đun.</summary>
public sealed class PhanQuyenViewModel
{
    public IReadOnlyList<NhomQuyen> Nhom { get; init; } = Array.Empty<NhomQuyen>();
    public IReadOnlyList<(string Ma, string TieuDe)> MoDun { get; init; } = Array.Empty<(string, string)>();
    /// <summary>Khóa "maNhom:maMoDun" → "X" hoặc "C".</summary>
    public IReadOnlyDictionary<string, string> Quyen { get; init; } = new Dictionary<string, string>();
}

public sealed class NhatKyLocViewModel
{
    /// <summary>"hd" nhật ký hoạt động, "dn" lịch sử đăng nhập.</summary>
    public string Tab { get; set; } = "hd";
    public DateOnly? TuNgay { get; set; }
    /// <summary>ma_tk.</summary>
    public int? NguoiDung { get; set; }
    public string? HanhDong { get; set; }
    public string? Bang { get; set; }
    public int Trang { get; set; } = 1;
}

public sealed class NhatKyIndexViewModel
{
    public required NhatKyLocViewModel Loc { get; init; }
    public required TrangDuLieu<NhatKy> Trang { get; init; }
    public TrangDuLieu<LichSuDangNhap>? DangNhap { get; init; }
    public int TongSoDong { get; init; }
    public IReadOnlyList<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> CacTaiKhoan { get; init; } = Array.Empty<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>();
    public IReadOnlyList<string> CacHanhDong { get; init; } = Array.Empty<string>();
    public IReadOnlyList<string> CacBang { get; init; } = Array.Empty<string>();
}

/// <summary>Thông tin một bản sao lưu (tệp JSON trong thư mục sao lưu, kèm mã băm SHA-256).</summary>
public sealed record BanSaoLuu(int So, DateTime Tg, string NguoiThucHien, string GhiChu, bool TuDong, long KichThuoc, string MaBam, bool ToanVen, string TenTep);

public sealed class SaoLuuIndexViewModel
{
    public IReadOnlyList<BanSaoLuu> BanSaoLuu { get; init; } = Array.Empty<BanSaoLuu>();
    public bool TuDongSaoLuu { get; init; }
    public int SoBanToiDa { get; init; }
    public string CheDoDuLieu { get; init; } = string.Empty;
}

public sealed class XacNhanLyDoViewModel
{
    public string HanhDong { get; set; } = string.Empty;
    public int? So { get; set; }
    public string NoiDung { get; set; } = string.Empty;

    [Display(Name = "Lý do")]
    [Required(ErrorMessage = "Phải nhập lý do.")]
    [StringLength(200)]
    public string? LyDo { get; set; }
}
