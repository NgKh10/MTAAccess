using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using MTAAccess.Web.Models.NghiepVu;

namespace MTAAccess.Web.ViewModels;

/// <summary>M10. Bộ lọc lịch sử ra vào (nhận từ chuỗi truy vấn GET).</summary>
public sealed class LichSuLocViewModel
{
    public DateOnly? TuNgay { get; set; }
    public DateOnly? DenNgay { get; set; }
    public string? DonVi { get; set; }
    public string? Loai { get; set; }
    /// <summary>dung: về đúng giờ; muon: về muộn, quá giờ; khong: có giấy, không ra.</summary>
    public string? KetQua { get; set; }

    [StringLength(50)]
    public string? TuKhoa { get; set; }

    public int Trang { get; set; } = 1;
}

public sealed class LichSuIndexViewModel
{
    public required LichSuLocViewModel Loc { get; init; }
    public required TrangDuLieu<DangKyInfo> Trang { get; init; }
    public IReadOnlyList<SelectListItem> CacDonVi { get; init; } = Array.Empty<SelectListItem>();
    public IReadOnlyList<SelectListItem> CacLoai { get; init; } = Array.Empty<SelectListItem>();
    public int TongSo { get; init; }
    public int DungGio { get; init; }
    public int VeMuon { get; init; }
    public int KhongRa { get; init; }
    public IReadOnlyDictionary<string, string> TenLop { get; init; } = new Dictionary<string, string>();
}

/// <summary>Hồ sơ ra vào của một học viên.</summary>
public sealed class HoSoHocVienViewModel
{
    public required HocVien HocVien { get; init; }
    public string TenLop { get; init; } = string.Empty;
    public string TenDaiDoi { get; init; } = string.Empty;
    public int RaNgoaiThangNay { get; init; }
    public int TranhThuThangNay { get; init; }
    public int ViPham30Ngay { get; init; }
    public IReadOnlyList<DangKyInfo> DangKys { get; init; } = Array.Empty<DangKyInfo>();
    public int TongDangKy { get; init; }
    public IReadOnlyList<ViPham> ViPhams { get; init; } = Array.Empty<ViPham>();
}

public sealed class TraCuuViewModel
{
    public string TuKhoa { get; init; } = string.Empty;
    public IReadOnlyList<HocVien> KetQua { get; init; } = Array.Empty<HocVien>();
    public IReadOnlyDictionary<string, string> TenLop { get; init; } = new Dictionary<string, string>();
    public IReadOnlyDictionary<string, string> TenDaiDoi { get; init; } = new Dictionary<string, string>();
}

/// <summary>M11. Bộ lọc danh sách vi phạm.</summary>
public sealed class ViPhamLocViewModel
{
    public DateOnly? TuNgay { get; set; }
    /// <summary>Tên vi phạm (ten_vipham).</summary>
    public string? Loi { get; set; }
    /// <summary>Mức độ "1", "2", "3"; rỗng là tất cả.</summary>
    public string? MucDo { get; set; }
    public int Trang { get; set; } = 1;
}

public sealed record DongSaiLech(DangKyInfo Info, string Loai, string Css, string ThucTe, string MucLech);

public sealed class ViPhamIndexViewModel
{
    public string Tab { get; init; } = "sl";
    public bool CoTabSaiLech { get; init; }
    public required ViPhamLocViewModel Loc { get; init; }
    public TrangDuLieu<ViPham>? Trang { get; init; }
    public IReadOnlyList<SelectListItem> CacLoi { get; init; } = Array.Empty<SelectListItem>();
    public IReadOnlyList<DongSaiLech> SaiLech { get; init; } = Array.Empty<DongSaiLech>();
    public bool DuocGhi { get; init; }
    public IReadOnlyDictionary<string, string> TenDaiDoi { get; init; } = new Dictionary<string, string>();
}

public sealed class ViPhamFormViewModel
{
    [Display(Name = "Mã học viên")]
    [Required(ErrorMessage = "Chưa nhập mã học viên.")]
    [StringLength(12)]
    public string? MaHv { get; set; }

    [Display(Name = "Tên vi phạm")]
    [Required(ErrorMessage = "Chưa nhập tên vi phạm.")]
    [StringLength(200, ErrorMessage = "Tên vi phạm tối đa 200 ký tự.")]
    public string? TenViPham { get; set; }

    [Display(Name = "Mức độ")]
    public MucDoViPham MucDo { get; set; } = MucDoViPham.Nhe;

    [Display(Name = "Thời gian")]
    [Required(ErrorMessage = "Chưa nhập thời gian.")]
    public DateTime? Tg { get; set; }

    public string? QuayLai { get; set; }
    public IReadOnlyList<(string Ma, string Ten)> GoiYHocVien { get; set; } = Array.Empty<(string, string)>();
}

