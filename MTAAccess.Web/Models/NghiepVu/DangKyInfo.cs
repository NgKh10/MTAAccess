namespace MTAAccess.Web.Models.NghiepVu;

/// <summary>
/// Một đơn kèm trạng thái tính được (suy ra từ trangthai_duyet, CAPPHATGIAY, LUOTRAVAO).
/// </summary>
public sealed class DangKyInfo
{
    public required DangKy DangKy { get; init; }
    public required LoaiRaNgoai Loai { get; init; }
    public required HocVien HocVien { get; init; }
    public required IReadOnlyList<PheDuyet> PheDuyets { get; init; }
    public TrangThaiDangKy TrangThai { get; set; }
    /// <summary>Quyết định của cấp cuối (khi đã duyệt đủ cấp).</summary>
    public PheDuyet? QuyetDinh { get; set; }
    /// <summary>Lần phát vé gần nhất (CAPPHATGIAY). Thi ngoại ngữ không có.</summary>
    public CapPhatGiay? CapGiay { get; set; }
    public LuotRaVao? Ra { get; set; }
    public LuotRaVao? Vao { get; set; }
    /// <summary>Số phút có mặt ở đại đội muộn hơn giờ phải có mặt (0 nếu đúng giờ).</summary>
    public int PhutMuon { get; set; }
    /// <summary>Số phút quá giờ chưa có mặt (chỉ khi trạng thái là QuaGio).</summary>
    public int PhutQuaGio { get; set; }
    public CapDonVi? CapKeTiep { get; set; }
    /// <summary>Lý do không duyệt (đọc từ NHATKYHD khi cần hiển thị).</summary>
    public string? LyDoTuChoi { get; set; }

    public string MaLop => HocVien.MaLop;
    public bool DaDuocDuyet => DangKy.TrangThaiDuyet == TrangThaiDuyet.DaDuyet;
    public bool DungVe => Loai.LoaiDon != LoaiDon.ThiNgoaiNgu;
    public GiayRaVao? Giay => CapGiay?.GiayRaVao;
    public string? SoVe => CapGiay?.SoGiay;
    public string? SoGiayTranhThu => DangKy.TranhThu?.SoGiayNp;
    public string? SoCongVan => DangKy.ThiNgoaiNgu?.SoCongVan;
    public PheDuyet? QuyetDinhTuChoi => PheDuyets.FirstOrDefault(p => p.KetQua == KetQuaDuyet.TuChoi);

    /// <summary>Giấy tờ học viên mang khi ra cổng: số vé (kèm số giấy tranh thủ) hoặc số công văn.</summary>
    public string GiayTo => DungVe
        ? (SoVe == null ? string.Empty : "Vé " + SoVe + (SoGiayTranhThu != null ? ", giấy nghỉ phép " + SoGiayTranhThu : string.Empty))
        : (SoCongVan == null ? string.Empty : "Công văn " + SoCongVan);

    public string VanBan
    {
        get
        {
            var t = TrangThai.Ten();
            if (TrangThai == TrangThaiDangKy.DaCapGiay && !DungVe)
            {
                t = "Đã duyệt, chờ ra cổng";
            }
            if (TrangThai == TrangThaiDangKy.KhongDuyet && QuyetDinhTuChoi != null)
            {
                t += " (" + QuyetDinhTuChoi.Cap.Ten() + ")";
            }
            if (TrangThai == TrangThaiDangKy.QuaGio)
            {
                t += " " + ThoiGian.ThoiLuong(PhutQuaGio);
            }
            return t;
        }
    }

    public string Css => TrangThai.Css();
}
