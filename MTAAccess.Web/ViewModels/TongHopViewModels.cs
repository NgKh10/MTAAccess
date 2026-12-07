using MTAAccess.Web.Models.NghiepVu;

namespace MTAAccess.Web.ViewModels;

/// <summary>Bộ chỉ số thống kê dùng chung cho các dòng báo cáo theo đơn vị và theo loại.</summary>
public sealed record ChiSoRaVao(int DangKy, int DuocDuyet, int KhongDuyet, int ThucTeRa, int VeDungGio, int VeMuon)
{
    public double TyLeThucHien => DuocDuyet == 0 ? 0 : Math.Round(ThucTeRa * 1000.0 / DuocDuyet) / 10;

    public static ChiSoRaVao Tu(IReadOnlyCollection<DangKyInfo> l) => new(
        l.Count,
        l.Count(i => i.DaDuocDuyet),
        l.Count(i => i.TrangThai == TrangThaiDangKy.KhongDuyet),
        l.Count(i => i.Ra != null),
        l.Count(i => i.Vao != null && i.PhutMuon == 0),
        l.Count(i => i.PhutMuon > 0 || i.TrangThai == TrangThaiDangKy.QuaGio));
}

public sealed record DongBaoCaoDonVi(string TenLop, string TenDaiDoi, int QuanSo, ChiSoRaVao ChiSo, int ViPham);
public sealed record DongBaoCaoLoai(string TenLoai, string CapDuyet, ChiSoRaVao ChiSo);
public sealed record DongBaoCaoViPham(string MaHv, string HoTen, string TenLop, string TenDaiDoi, int SoViPham, int VeMuon, string CacLoi, int NghiemTrong);
public sealed record DongBaoCaoGiay(string TenDaiDoi, int DinhMuc, int TongSo, int TrongKho, int DangCap, int LuotCap, int DaThuHoi, int Mat);

/// <summary>M12. Thống kê, báo cáo theo 4 mẫu.</summary>
public sealed class BaoCaoViewModel
{
    public string Tab { get; init; } = "dv";
    public DateOnly TuNgay { get; init; }
    public DateOnly DenNgay { get; init; }
    public string TieuDe { get; init; } = string.Empty;
    public IReadOnlyList<DongBaoCaoDonVi> TheoDonVi { get; init; } = Array.Empty<DongBaoCaoDonVi>();
    public DongBaoCaoDonVi? TongDonVi { get; init; }
    public IReadOnlyList<DongBaoCaoLoai> TheoLoai { get; init; } = Array.Empty<DongBaoCaoLoai>();
    public ChiSoRaVao? TongLoai { get; init; }
    public IReadOnlyList<DongBaoCaoViPham> ViPham { get; init; } = Array.Empty<DongBaoCaoViPham>();
    public IReadOnlyList<DongBaoCaoGiay> Giay { get; init; } = Array.Empty<DongBaoCaoGiay>();
    public string NguoiLap { get; init; } = string.Empty;
    public string TenDonVi { get; init; } = string.Empty;
    public DateTime NgayLap { get; init; }

    public static readonly IReadOnlyDictionary<string, string> CacTieuDe = new Dictionary<string, string>
    {
        ["dv"] = "BÁO CÁO TỔNG HỢP TÌNH HÌNH RA VÀO THEO ĐƠN VỊ",
        ["loai"] = "BÁO CÁO TÌNH HÌNH RA VÀO THEO LOẠI",
        ["vp"] = "DANH SÁCH HỌC VIÊN VI PHẠM KHI RA VÀO",
        ["giay"] = "BÁO CÁO TÌNH HÌNH SỬ DỤNG VÉ RA VÀO"
    };
}

public sealed record DongDoiChieuTuan(int KeHoach, int ThucTe, int VeMuon);
public sealed record DongDoiChieuDonVi(string TenDonVi, IReadOnlyList<DongDoiChieuTuan> Tuan, bool CanhBao);
public sealed record DongCanhBao(string Muc, string NoiDung, string HuongXuLy)
{
    public string Css => Muc == "Cao" ? "st-err" : Muc == "Trung bình" ? "st-wait" : string.Empty;
}
public sealed record DongThamSo(string Ma, string MoTa, int GiaTri);

/// <summary>M13. Hỗ trợ ra quyết định: đối chiếu kế hoạch – thực tế, cảnh báo, đề xuất, tham số quy tắc.</summary>
public sealed class DieuHanhViewModel
{
    public IReadOnlyList<DateTime> CacTuan { get; init; } = Array.Empty<DateTime>();
    public IReadOnlyList<DongDoiChieuDonVi> DoiChieu { get; init; } = Array.Empty<DongDoiChieuDonVi>();
    public int NguongVeMuon { get; init; }
    public IReadOnlyList<DongCanhBao> CanhBao { get; init; } = Array.Empty<DongCanhBao>();
    public IReadOnlyList<DongThamSo> ThamSo { get; init; } = Array.Empty<DongThamSo>();
    public IReadOnlyList<DangKyChoDuyet> DeXuat { get; init; } = Array.Empty<DangKyChoDuyet>();
    public bool DuocSuaThamSo { get; init; }
}

public sealed class ThamSoFormViewModel
{
    public Dictionary<string, int> GiaTri { get; set; } = new();
}

/// <summary>Trang làm việc: công việc cần xử lý theo vai trò và tình hình trong ngày.</summary>
public sealed class DashboardViewModel
{
    public string TenDonVi { get; init; } = string.Empty;
    public DateTime HomNay { get; init; }
    public IReadOnlyList<CongViec> CongViec { get; init; } = Array.Empty<CongViec>();
    public IReadOnlyList<DangKyInfo> RaNgoaiTrongNgay { get; init; } = Array.Empty<DangKyInfo>();
    public IReadOnlyList<NhatKy> ThaoTacGanDay { get; init; } = Array.Empty<NhatKy>();
    public bool LaQuanTri { get; init; }
    public IReadOnlyDictionary<string, string> TenLop { get; init; } = new Dictionary<string, string>();
}

public sealed record CongViec(string NoiDung, string SoLuong, bool CanChuY, string Controller, string? Tab = null);
