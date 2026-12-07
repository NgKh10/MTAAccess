using System.ComponentModel.DataAnnotations;
using MTAAccess.Web.Models.NghiepVu;

namespace MTAAccess.Web.ViewModels;

public sealed record DangKyChoDuyet(DangKyInfo Info, DeXuat DeXuat, string TenLop, string TenDaiDoi);

/// <summary>M05. Màn hình xét duyệt của Đại đội.</summary>
public sealed class XetDuyetIndexViewModel
{
    public string Tab { get; init; } = "cho";
    public string TenDonVi { get; init; } = string.Empty;
    public bool DuocDuyet { get; init; }
    public IReadOnlyList<DangKyChoDuyet> ChoXet { get; init; } = Array.Empty<DangKyChoDuyet>();
    /// <summary>Định mức vé của đại đội và chỉ tiêu từng lớp trong ngày đang xem.</summary>
    public IReadOnlyList<string> ChiTieuNgay { get; init; } = Array.Empty<string>();
    /// <summary>Gợi ý họ tên chỉ huy ký (lần ký gần nhất của tài khoản).</summary>
    public string NguoiKy { get; init; } = string.Empty;
    public IReadOnlyList<DangKyInfo> DaXet { get; init; } = Array.Empty<DangKyInfo>();
    public DateOnly NgayDi { get; init; }
    public IReadOnlyList<DangKyInfo> DanhSachNgay { get; init; } = Array.Empty<DangKyInfo>();
    public IReadOnlyDictionary<string, string> TenLop { get; init; } = new Dictionary<string, string>();
}

/// <summary>M07. Màn hình phê duyệt của Tiểu đoàn, Học viện.</summary>
public sealed class PheDuyetIndexViewModel
{
    public string Tab { get; init; } = "cho";
    public string TenDonVi { get; init; } = string.Empty;
    public CapDonVi? Cap { get; init; }
    public bool DuocDuyet { get; init; }
    public IReadOnlyList<DangKyChoDuyet> ChoDuyet { get; init; } = Array.Empty<DangKyChoDuyet>();
    public IReadOnlyList<DangKyInfo> DaDuyet { get; init; } = Array.Empty<DangKyInfo>();
    public IReadOnlyDictionary<int, string> TenTaiKhoan { get; init; } = new Dictionary<int, string>();
    public string NguoiKy { get; init; } = string.Empty;
}

/// <summary>Quyết định cho nhiều đăng ký một lúc (dùng chung cho M05 và M07).</summary>
public sealed class QuyetDinhViewModel
{
    [Required(ErrorMessage = "Chưa chọn đăng ký nào.")]
    [MinLength(1, ErrorMessage = "Chưa chọn đăng ký nào.")]
    public List<string> MaDk { get; set; } = new();

    public bool DongY { get; set; }

    /// <summary>Họ tên chỉ huy ký, ghi vào cột ký của cấp (ch_c, ch_tieudoan, ch_pheduyet, ch_d, thutruong_hv, thutruong_hocvien).</summary>
    [StringLength(50, ErrorMessage = "Họ tên người ký tối đa 50 ký tự.")]
    public string? NguoiKy { get; set; }

    [StringLength(300, ErrorMessage = "Lý do tối đa 300 ký tự.")]
    public string? LyDo { get; set; }

    /// <summary>Vẫn duyệt các đăng ký mà hệ thống không đề nghị.</summary>
    public bool BoQuaDeXuat { get; set; }
}

/// <summary>Bản in danh sách (đề nghị ra ngoài của Đại đội, tổng hợp của Tiểu đoàn).</summary>
public sealed class BanInDanhSachViewModel
{
    public string DonViBenTrai { get; init; } = string.Empty;
    /// <summary>Tiểu đoàn của học viên hoặc đại đội trong bản in.</summary>
    public string TenTieuDoan { get; init; } = string.Empty;
    public string TenDonVi { get; init; } = string.Empty;
    public string TieuDe { get; init; } = string.Empty;
    public string? PhuDe { get; init; }
    public string LoaiBan { get; init; } = string.Empty;
    public IReadOnlyList<DangKyInfo> Muc { get; init; } = Array.Empty<DangKyInfo>();
    public IReadOnlyDictionary<string, string> TenLop { get; init; } = new Dictionary<string, string>();
    public IReadOnlyDictionary<string, string> TenDaiDoi { get; init; } = new Dictionary<string, string>();
    public IReadOnlyDictionary<string, string> ChucVu { get; init; } = new Dictionary<string, string>();
    public IReadOnlyDictionary<string, KhuVuc> KhuVuc { get; init; } = new Dictionary<string, KhuVuc>();
    public string NguoiKy { get; init; } = string.Empty;
    public DateTime NgayIn { get; init; }
}

public sealed record NhomTongHop(DonVi DaiDoi, DinhMucVe DinhMuc, IReadOnlyList<DangKyInfo> Muc);
public sealed record DongTheoDoiDaiDoi(string TenDaiDoi, int DuocDuyet, int TranhThu, int DaRa, int VeMuon, int QuaGio);

/// <summary>M06. Tổng hợp của Tiểu đoàn.</summary>
public sealed class TongHopIndexViewModel
{
    public string Tab { get; init; } = "tt";
    public string TenDonVi { get; init; } = string.Empty;
    public IReadOnlyList<NhomTongHop> Nhom { get; init; } = Array.Empty<NhomTongHop>();
    public DateOnly TuNgay { get; init; }
    public DateOnly DenNgay { get; init; }
    public IReadOnlyList<DongTheoDoiDaiDoi> TheoDaiDoi { get; init; } = Array.Empty<DongTheoDoiDaiDoi>();
    public IReadOnlyList<DangKyInfo> ChiTiet { get; init; } = Array.Empty<DangKyInfo>();
    public IReadOnlyDictionary<string, string> TenDaiDoi { get; init; } = new Dictionary<string, string>();
    public IReadOnlyList<CongVanDong> CongVan { get; init; } = Array.Empty<CongVanDong>();
    public bool DuocLapCongVan { get; init; }
    /// <summary>Học viên của tiểu đoàn để chọn vào công văn thi ngoại ngữ.</summary>
    public IReadOnlyList<HocVien> CacHocVien { get; init; } = Array.Empty<HocVien>();
    public string NguoiKy { get; init; } = string.Empty;
    public DateOnly NgayHienTai { get; init; }
}

public sealed record CongVanDong(string SoCongVan, DateOnly NgayQd, int SoHocVien, TrangThaiDuyet TrangThai);

/// <summary>M06. Tiểu đoàn lập công văn thi ngoại ngữ (THINGOAINGU) và danh sách học viên (CT_THINGOAINGU), trình Học viện.</summary>
public sealed class LapCongVanViewModel
{
    [StringLength(20, ErrorMessage = "Số công văn tối đa 20 ký tự.")]
    public string? SoCongVan { get; set; }

    public DateOnly? NgayQd { get; set; }

    /// <summary>chihuy_d: chỉ huy tiểu đoàn ký công văn.</summary>
    [StringLength(50, ErrorMessage = "Họ tên người ký tối đa 50 ký tự.")]
    public string? NguoiKy { get; set; }

    public DateTime? TgDi { get; set; }
    public DateTime? TgVe { get; set; }

    [StringLength(200, ErrorMessage = "Địa điểm tối đa 200 ký tự.")]
    public string? DiaDiem { get; set; }

    public List<string> MaHv { get; set; } = new();
}
