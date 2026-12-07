using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using MTAAccess.Web.Validators;

namespace MTAAccess.Web.ViewModels;

/// <summary>Một dòng danh mục kèm cờ "đang được sử dụng" (không cho xóa).</summary>
public sealed record DongDanhMuc<T>(T DuLieu, bool DangDung);

/// <summary>M02. Trang danh mục (mỗi danh mục một tab, một bảng riêng).</summary>
public sealed class DanhMucIndexViewModel
{
    public string Tab { get; init; } = "cap_bac";
    public bool DuocSua { get; init; }
    public IReadOnlyList<DongDanhMuc<CapBac>> CapBac { get; init; } = Array.Empty<DongDanhMuc<CapBac>>();
    public IReadOnlyList<DongDanhMuc<ChucVu>> ChucVu { get; init; } = Array.Empty<DongDanhMuc<ChucVu>>();
    // Tab "quy_dinh": cấu hình QuyDinh (chỉ đọc).
    public IReadOnlyList<KhungGio> KhungGio { get; init; } = Array.Empty<KhungGio>();
    public IReadOnlyList<(string NamThu, decimal TyLe)> TyLeVe { get; init; } = Array.Empty<(string, decimal)>();
    public IReadOnlyList<(string DonVi, int Nam)> NamNhapHoc { get; init; } = Array.Empty<(string, int)>();
    public int ThangLenNam { get; init; }
    public IReadOnlyDictionary<string, string> TenDonVi { get; init; } = new Dictionary<string, string>();
    public int SoBanGhi => Tab == "chuc_vu" ? ChucVu.Count : CapBac.Count;
}

public sealed class DonViIndexViewModel
{
    public bool DuocSua { get; init; }
    public IReadOnlyList<DongDanhMuc<DonVi>> DonVi { get; init; } = Array.Empty<DongDanhMuc<DonVi>>();
    public IReadOnlyDictionary<string, string> TenDonVi { get; init; } = new Dictionary<string, string>();
}

public sealed class DonViFormViewModel
{
    public bool LaSua { get; set; }

    [Display(Name = "Mã đơn vị")]
    [Required(ErrorMessage = "Chưa nhập mã đơn vị.")]
    [StringLength(10, ErrorMessage = "Mã đơn vị tối đa 10 ký tự.")]
    [MaDinhDanh]
    public string? MaDv { get; set; }

    [Display(Name = "Tên đơn vị")]
    [Required(ErrorMessage = "Chưa nhập tên đơn vị.")]
    [StringLength(60)]
    public string? TenDv { get; set; }

    [Display(Name = "Cấp")]
    [Required]
    public CapDonVi CapDv { get; set; } = CapDonVi.Lop;

    [Display(Name = "Đơn vị cấp trên")]
    public string? MaDvCha { get; set; }

    public IReadOnlyList<SelectListItem> CacDonViCha { get; set; } = Array.Empty<SelectListItem>();
}

/// <summary>Biểu mẫu chung cho danh mục chỉ có mã số và tên (cấp bậc, chức vụ).</summary>
public sealed class DanhMucTenFormViewModel
{
    public string Loai { get; set; } = "cap_bac";
    public byte Ma { get; set; }
    public bool LaSua { get; set; }

    [Display(Name = "Tên")]
    [Required(ErrorMessage = "Chưa nhập tên.")]
    [StringLength(40)]
    public string? Ten { get; set; }

    public string TieuDe => Loai == "chuc_vu" ? "chức vụ" : "cấp bậc";
}

/// <summary>M03. Lọc danh sách học viên.</summary>
public sealed class NhanSuLocViewModel
{
    public string? DonVi { get; set; }

    [StringLength(50)]
    public string? TuKhoa { get; set; }

    public int Trang { get; set; } = 1;
}

public sealed class HocVienIndexViewModel
{
    public required NhanSuLocViewModel Loc { get; init; }
    public required TrangDuLieu<DongDanhMuc<HocVien>> Trang { get; init; }
    public IReadOnlyList<SelectListItem> CacDonVi { get; init; } = Array.Empty<SelectListItem>();
    public IReadOnlyList<(string TenLop, int QuanSo)> QuanSo { get; init; } = Array.Empty<(string, int)>();
    public bool DuocSua { get; init; }
    public IReadOnlyDictionary<string, string> TenDonVi { get; init; } = new Dictionary<string, string>();
}

public sealed class HocVienFormViewModel
{
    public bool LaSua { get; set; }

    [Display(Name = "Mã học viên")]
    [Required(ErrorMessage = "Chưa nhập mã học viên.")]
    [StringLength(12)]
    [MaDinhDanh]
    public string? MaHv { get; set; }

    [Display(Name = "Họ và tên")]
    [Required(ErrorMessage = "Chưa nhập họ tên.")]
    [StringLength(50)]
    public string? HoTen { get; set; }

    [Display(Name = "Cấp bậc")]
    [Required]
    public byte MaCapBac { get; set; }

    [Display(Name = "Chức vụ")]
    [Required]
    public byte MaChucVu { get; set; }

    [Display(Name = "Lớp")]
    [Required(ErrorMessage = "Chưa chọn lớp.")]
    public string? MaLop { get; set; }

    public IReadOnlyList<SelectListItem> CacCapBac { get; set; } = Array.Empty<SelectListItem>();
    public IReadOnlyList<SelectListItem> CacChucVu { get; set; } = Array.Empty<SelectListItem>();
    public IReadOnlyList<SelectListItem> CacLop { get; set; } = Array.Empty<SelectListItem>();
}

