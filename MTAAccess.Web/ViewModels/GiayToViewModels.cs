using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using MTAAccess.Web.Models.NghiepVu;

namespace MTAAccess.Web.ViewModels;

public sealed record DongChoCapGiay(DangKyInfo Info, IReadOnlyList<GiayRaVao> VeTrongTu);

/// <summary>M08. Phát vé và xác nhận có mặt (thu vé).</summary>
public sealed class CapGiayIndexViewModel
{
    public string Tab { get; init; } = "cap";
    public string TenDonVi { get; init; } = string.Empty;
    public bool DuocCapNhat { get; init; }
    public IReadOnlyList<DongChoCapGiay> ChoCap { get; init; } = Array.Empty<DongChoCapGiay>();
    public IReadOnlyList<DangKyInfo> DangCap { get; init; } = Array.Empty<DangKyInfo>();
}

public sealed record DongKhoGiay(GiayRaVao Giay, int SoLanCap, DateTime? LanCapCuoi, HocVien? HocVien);

/// <summary>M08. Tủ vé của đại đội và định mức vé theo quân số, năm học.</summary>
public sealed class KhoGiayViewModel
{
    public string TenDonVi { get; init; } = string.Empty;
    public string MaDv { get; init; } = string.Empty;
    public IReadOnlyList<SelectListItem> CacDaiDoi { get; init; } = Array.Empty<SelectListItem>();
    public IReadOnlyList<DongKhoGiay> Giay { get; init; } = Array.Empty<DongKhoGiay>();
    public DinhMucVe? DinhMuc { get; init; }
    public bool DuocCapNhat { get; init; }
    public int Dem(TrangThaiGiay t) => Giay.Count(g => g.Giay.TrangThai == t);
    public bool ThieuVe => DinhMuc != null && DinhMuc.ConThieu > 0;
}

public sealed class BaoMatGiayViewModel
{
    [Required]
    public string SoGiay { get; set; } = string.Empty;

    [Display(Name = "Nội dung sự việc")]
    [Required(ErrorMessage = "Phải nhập nội dung sự việc.")]
    [StringLength(200)]
    public string? NoiDung { get; set; }
}

/// <summary>Bản in giấy tranh thủ (số TRANHTHU.so_giaytt).</summary>
public sealed class GiayNghiPhepViewModel
{
    public required DangKyInfo Info { get; init; }
    public string SoGiay { get; init; } = string.Empty;
    public string TenLop { get; init; } = string.Empty;
    public string TenDaiDoi { get; init; } = string.Empty;
    public string TenTieuDoan { get; init; } = string.Empty;
    public string TenChucVu { get; init; } = string.Empty;
    public DateTime NgayIn { get; init; }
    public bool MienNam => Info.DangKy.MaLoai == MaLoaiRaNgoai.TranhThuNam;
}

/// <summary>M09. Màn hình cổng: kiểm tra giấy, ghi lượt ra vào.</summary>
public sealed class CongIndexViewModel
{
    public DateTime Ngay { get; init; }
    public string? Ma { get; init; }
    public KetQuaKiemTraCong? KetQuaKiemTra { get; init; }
    public bool DuocGhi { get; init; }
    public IReadOnlyList<DangKyInfo> ChoRa { get; init; } = Array.Empty<DangKyInfo>();
    public IReadOnlyList<DangKyInfo> DangONgoai { get; init; } = Array.Empty<DangKyInfo>();
    public IReadOnlyList<DongLuotTrongNgay> LuotTrongNgay { get; init; } = Array.Empty<DongLuotTrongNgay>();
    public IReadOnlyDictionary<string, string> TenLop { get; init; } = new Dictionary<string, string>();
    public IReadOnlyDictionary<string, string> TenDaiDoi { get; init; } = new Dictionary<string, string>();
}

public sealed record DongLuotTrongNgay(DateTime Gio, HuongRaVao Huong, string HoTen, string SoGiay, string VeBinh);

/// <summary>Kết quả tra số vé, số giấy tranh thủ hoặc mã học viên tại cổng.</summary>
public sealed class KetQuaKiemTraCong
{
    public bool HopLe { get; init; }
    public string? LyDoKhongHopLe { get; init; }
    public string? MaHvGhiViPham { get; init; }
    public DangKyInfo? Info { get; init; }
    public HuongRaVao Huong { get; init; }
    public string? CanhBao { get; init; }
    public bool CanhBaoNghiemTrong { get; init; }
    public bool BiChan { get; init; }
    public string TenLop { get; init; } = string.Empty;
    public string TenDaiDoi { get; init; } = string.Empty;
}

public sealed class GhiLuotViewModel
{
    /// <summary>Khóa đơn đang soát (R…, T…, N…).</summary>
    [Required]
    public string MaDk { get; set; } = string.Empty;
    public HuongRaVao Huong { get; set; }
    /// <summary>Đạt yêu cầu lễ tiết, tác phong, đồ dùng mang theo.</summary>
    public bool DatYeuCau { get; set; }
    public string? Ma { get; set; }
}
