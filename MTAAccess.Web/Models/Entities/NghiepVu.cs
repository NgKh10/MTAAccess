namespace MTAAccess.Web.Models.Entities;

/// <summary>Bảng RANGOAI: đơn ra ngoài ngày nghỉ cuối tuần hoặc giờ nghỉ ngày hành chính của một học viên.</summary>
public class RaNgoai
{
    /// <summary>ma_rangoai.</summary>
    public int MaRaNgoai { get; set; }
    /// <summary>ma_hv.</summary>
    public string MaHv { get; set; } = string.Empty;
    /// <summary>loai_rangoai: 1 ngày nghỉ cuối tuần, 2 giờ nghỉ ngày hành chính.</summary>
    public LoaiRaNgoaiMa LoaiRaNgoai { get; set; }
    /// <summary>ngay_dk: thời điểm lớp lập đơn.</summary>
    public DateTime NgayDk { get; set; }
    /// <summary>thoigian_ra.</summary>
    public DateTime TgRa { get; set; }
    /// <summary>thoigian_vao: giờ phải có mặt ở đại đội.</summary>
    public DateTime TgVao { get; set; }
    /// <summary>diadiem_rn.</summary>
    public string DiaDiem { get; set; } = string.Empty;
    /// <summary>lydo_rn.</summary>
    public string LyDo { get; set; } = string.Empty;
    /// <summary>ch_c: chỉ huy đại đội ký.</summary>
    public string? ChC { get; set; }
    /// <summary>ch_tieudoan: chỉ huy tiểu đoàn ký (chỉ khi quy định yêu cầu tiểu đoàn duyệt).</summary>
    public string? ChTieuDoan { get; set; }
    /// <summary>trangthai_duyet.</summary>
    public TrangThaiDuyet TrangThaiDuyet { get; set; }
    /// <summary>ma_nd: người dùng lập đơn.</summary>
    public int MaNd { get; set; }
    /// <summary>ten_nd: tên người lập (lưu kèm để in).</summary>
    public string TenNd { get; set; } = string.Empty;

    public HocVien? HocVien { get; set; }
    public NguoiDung? NguoiDung { get; set; }
}

/// <summary>Bảng TRANHTHU: đơn tranh thủ về địa phương; so_giaynp là số giấy nghỉ phép riêng của mỗi lần về.</summary>
public class TranhThu
{
    /// <summary>so_giaynp.</summary>
    public string SoGiayNp { get; set; } = string.Empty;
    /// <summary>ma_hv.</summary>
    public string MaHv { get; set; } = string.Empty;
    /// <summary>ngaylap.</summary>
    public DateTime NgayLap { get; set; }
    /// <summary>thoigian_nghi: thời điểm bắt đầu nghỉ (rời đơn vị).</summary>
    public DateTime TgNghi { get; set; }
    /// <summary>thoigian_traphep: giờ phải có mặt ở đại đội.</summary>
    public DateTime TgTraPhep { get; set; }
    /// <summary>diadiem_tt: "Tỉnh, chi tiết". Tỉnh quyết định tranh thủ miền Bắc hay miền Nam.</summary>
    public string DiaDiem { get; set; } = string.Empty;
    /// <summary>lydo_tt.</summary>
    public string LyDo { get; set; } = string.Empty;
    /// <summary>ch_pheduyet: chỉ huy đại đội ký.</summary>
    public string? ChPheDuyet { get; set; }
    /// <summary>ch_d: chỉ huy tiểu đoàn ký.</summary>
    public string? ChD { get; set; }
    /// <summary>thutruong_hv: thủ trưởng Học viện ký (tranh thủ miền Nam).</summary>
    public string? ThuTruongHv { get; set; }
    /// <summary>trangthai_duyet.</summary>
    public TrangThaiDuyet TrangThaiDuyet { get; set; }
    /// <summary>ma_nd.</summary>
    public int MaNd { get; set; }
    /// <summary>ten_nd.</summary>
    public string TenNd { get; set; } = string.Empty;

    public HocVien? HocVien { get; set; }
    public NguoiDung? NguoiDung { get; set; }
}

/// <summary>Bảng THINGOAINGU: công văn của tiểu đoàn đề nghị cho học viên ra ngoài thi ngoại ngữ, Học viện duyệt.</summary>
public class ThiNgoaiNgu
{
    /// <summary>so_congvan.</summary>
    public string SoCongVan { get; set; } = string.Empty;
    /// <summary>ngay_qd.</summary>
    public DateOnly NgayQd { get; set; }
    /// <summary>donvi_denghi: tiểu đoàn lập công văn.</summary>
    public string MaDvDeNghi { get; set; } = string.Empty;
    /// <summary>chihuy_d: chỉ huy tiểu đoàn ký công văn.</summary>
    public string? ChiHuyD { get; set; }
    /// <summary>thutruong_hocvien: thủ trưởng Học viện duyệt.</summary>
    public string? ThuTruongHocVien { get; set; }
    /// <summary>trangthai_duyet: 0 nháp, 3 chờ Học viện, 4 đã duyệt, 5 không duyệt.</summary>
    public TrangThaiDuyet TrangThaiDuyet { get; set; }
    /// <summary>ma_nd.</summary>
    public int MaNd { get; set; }
    /// <summary>ten_nd.</summary>
    public string TenNd { get; set; } = string.Empty;

    public DonVi? DonViDeNghi { get; set; }
    public NguoiDung? NguoiDung { get; set; }
    public ICollection<CtThiNgoaiNgu> ChiTiets { get; set; } = new List<CtThiNgoaiNgu>();
}

/// <summary>Bảng CT_THINGOAINGU: học viên có tên trong công văn thi ngoại ngữ (khóa chính so_congvan + ma_hv).</summary>
public class CtThiNgoaiNgu
{
    /// <summary>so_congvan.</summary>
    public string SoCongVan { get; set; } = string.Empty;
    /// <summary>ma_hv.</summary>
    public string MaHv { get; set; } = string.Empty;
    /// <summary>thoigian_di.</summary>
    public DateTime TgDi { get; set; }
    /// <summary>thoigian_ve.</summary>
    public DateTime TgVe { get; set; }
    /// <summary>diadiem: địa điểm thi.</summary>
    public string DiaDiem { get; set; } = string.Empty;

    public ThiNgoaiNgu? CongVan { get; set; }
    public HocVien? HocVien { get; set; }
}

/// <summary>Bảng GIAYRAVAO: vé ra vào của đại đội (dùng lại nhiều lần; vé và tích kê in cùng số).</summary>
public class GiayRaVao
{
    /// <summary>so_giay.</summary>
    public string SoGiay { get; set; } = string.Empty;
    /// <summary>loaigiay.</summary>
    public LoaiGiay LoaiGiay { get; set; } = LoaiGiay.VeRaVao;
    /// <summary>donvi: đại đội giữ vé.</summary>
    public string MaDv { get; set; } = string.Empty;
    /// <summary>trangthai_giay.</summary>
    public TrangThaiGiay TrangThai { get; set; }
    /// <summary>trangthai_tichke.</summary>
    public TrangThaiTichKe TrangThaiTichKe { get; set; }

    public DonVi? DonVi { get; set; }
    public ICollection<CapPhatGiay> CapPhats { get; set; } = new List<CapPhatGiay>();
}

/// <summary>
/// Bảng CAPPHATGIAY: một lần đại đội phát vé và thu lại. Ra ngoài ghi ma_rangoai; tranh thủ ghi so_giaynp
/// (học viên mang vé kèm giấy nghỉ phép).
/// </summary>
public class CapPhatGiay
{
    /// <summary>ma_lancap.</summary>
    public int MaLanCap { get; set; }
    /// <summary>so_giay.</summary>
    public string SoGiay { get; set; } = string.Empty;
    /// <summary>so_giaynp.</summary>
    public string? SoGiayNp { get; set; }
    /// <summary>ma_rangoai.</summary>
    public int? MaRaNgoai { get; set; }
    /// <summary>nguoicap: tên người dùng phát vé.</summary>
    public string NguoiCap { get; set; } = string.Empty;
    /// <summary>thoigian_cap.</summary>
    public DateTime TgCap { get; set; }
    /// <summary>thoigian_thu.</summary>
    public DateTime? TgThu { get; set; }

    public GiayRaVao? GiayRaVao { get; set; }
    public TranhThu? TranhThu { get; set; }
    public RaNgoai? RaNgoai { get; set; }
}

/// <summary>
/// Bảng LUOTRAVAO: mỗi lượt ra, vào cổng hoặc xác nhận có mặt ở đại đội là một dòng. Ra ngoài, tranh thủ gắn với lần
/// cấp vé (ma_lancap); thi ngoại ngữ gắn với công văn (so_congvan, ma_hv). Cổng không soát giờ; so_phutmuon ghi khi
/// đại đội xác nhận có mặt.
/// </summary>
public class LuotRaVao
{
    /// <summary>ma_luot.</summary>
    public int MaLuot { get; set; }
    /// <summary>ma_lancap.</summary>
    public int? MaLanCap { get; set; }
    /// <summary>so_congvan.</summary>
    public string? SoCongVan { get; set; }
    /// <summary>ma_hv.</summary>
    public string MaHv { get; set; } = string.Empty;
    /// <summary>huongdi: 1 ra cổng, 2 vào cổng, 3 có mặt ở đại đội.</summary>
    public HuongRaVao Huong { get; set; }
    /// <summary>thoigian_ghi.</summary>
    public DateTime TgGhi { get; set; }
    /// <summary>nguoi_ghi: tên người dùng ghi lượt.</summary>
    public string NguoiGhi { get; set; } = string.Empty;
    /// <summary>so_phutmuon: số phút có mặt muộn (chỉ ở lượt có mặt).</summary>
    public int? SoPhutMuon { get; set; }

    public CapPhatGiay? CapPhat { get; set; }
    public CtThiNgoaiNgu? CtThiNgoaiNgu { get; set; }
    public HocVien? HocVien { get; set; }
}

/// <summary>Bảng VIPHAM: vi phạm phát hiện ở cổng hoặc ở đại đội.</summary>
public class ViPham
{
    /// <summary>ma_vipham.</summary>
    public int MaVp { get; set; }
    /// <summary>ma_hv.</summary>
    public string MaHv { get; set; } = string.Empty;
    /// <summary>ma_luotravao: lượt ra vào liên quan (nếu có).</summary>
    public int? MaLuot { get; set; }
    /// <summary>ten_vipham.</summary>
    public string TenViPham { get; set; } = string.Empty;
    /// <summary>mucdo.</summary>
    public MucDoViPham MucDo { get; set; }
    /// <summary>ngay_ghinhan.</summary>
    public DateTime Tg { get; set; }
    /// <summary>ma_nd: người dùng ghi nhận.</summary>
    public int MaNd { get; set; }
    /// <summary>ten_nd.</summary>
    public string TenNd { get; set; } = string.Empty;

    public HocVien? HocVien { get; set; }
    public LuotRaVao? LuotRaVao { get; set; }
    public NguoiDung? NguoiDung { get; set; }
}
