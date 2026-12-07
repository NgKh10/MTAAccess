namespace MTAAccess.Web.Models.NghiepVu;

/// <summary>
/// Một lần ra ngoài của một học viên, đọc từ một trong ba bảng RANGOAI, TRANHTHU hoặc CT_THINGOAINGU (kèm THINGOAINGU).
/// Không phải bảng: lớp này gom ba loại đơn về một dạng chung để xét duyệt, phát vé, soát cổng, thống kê.
/// Khóa MaDk ghép từ khóa chính của bảng gốc: R{ma_rangoai}, T{so_giaynp}, N{so_congvan|ma_hv mã hóa}.
/// </summary>
public sealed class DangKy
{
    public string MaDk { get; set; } = string.Empty;
    public LoaiDon LoaiDon { get; set; }
    public string MaHv { get; set; } = string.Empty;
    public HocVien? HocVien { get; set; }
    public DateTime NgayLap { get; set; }
    public DateTime TgDi { get; set; }
    /// <summary>Giờ phải có mặt ở đại đội.</summary>
    public DateTime TgVe { get; set; }
    public string NoiDen { get; set; } = string.Empty;
    public string LyDo { get; set; } = string.Empty;
    public TrangThaiDuyet TrangThaiDuyet { get; set; }
    public int MaNd { get; set; }
    public string TenNd { get; set; } = string.Empty;
    /// <summary>Khu vực của tranh thủ, suy ra từ tỉnh trong diadiem_tt.</summary>
    public KhuVuc KhuVuc { get; set; } = KhuVuc.MienBac;

    public RaNgoai? RaNgoai { get; set; }
    public TranhThu? TranhThu { get; set; }
    public CtThiNgoaiNgu? ThiNgoaiNgu { get; set; }
    public List<CapPhatGiay> CapGiays { get; set; } = new();
    public List<LuotRaVao> LuotRaVaos { get; set; } = new();

    public string MaLoai => LoaiDon switch
    {
        LoaiDon.TranhThu => KhuVuc == KhuVuc.MienNam ? MaLoaiRaNgoai.TranhThuNam : MaLoaiRaNgoai.TranhThuBac,
        LoaiDon.ThiNgoaiNgu => MaLoaiRaNgoai.NgoaiNgu,
        _ => RaNgoai?.LoaiRaNgoai == LoaiRaNgoaiMa.GioNghi ? MaLoaiRaNgoai.GioNghi : MaLoaiRaNgoai.NgayNghi
    };

    public LoaiRaNgoai LoaiRaNgoai => LoaiRaNgoai.Lay(MaLoai);

    /// <summary>Lượt có mặt ở đại đội (mốc kết thúc một lần ra ngoài).</summary>
    public LuotRaVao? LuotCoMat => LuotRaVaos.FirstOrDefault(l => l.Huong == HuongRaVao.CoMat);
    public DateTime? TgCoMat => LuotCoMat?.TgGhi;

    /// <summary>Chữ ký theo cấp, đọc từ các cột ký của bảng gốc.</summary>
    public string? ChuKy(CapDonVi cap) => (LoaiDon, cap) switch
    {
        (LoaiDon.RaNgoai, CapDonVi.DaiDoi) => RaNgoai?.ChC,
        (LoaiDon.RaNgoai, CapDonVi.TieuDoan) => RaNgoai?.ChTieuDoan,
        (LoaiDon.TranhThu, CapDonVi.DaiDoi) => TranhThu?.ChPheDuyet,
        (LoaiDon.TranhThu, CapDonVi.TieuDoan) => TranhThu?.ChD,
        (LoaiDon.TranhThu, CapDonVi.HocVien) => TranhThu?.ThuTruongHv,
        (LoaiDon.ThiNgoaiNgu, CapDonVi.TieuDoan) => ThiNgoaiNgu?.CongVan?.ChiHuyD,
        (LoaiDon.ThiNgoaiNgu, CapDonVi.HocVien) => ThiNgoaiNgu?.CongVan?.ThuTruongHocVien,
        _ => null
    };

    /// <summary>Các quyết định đã có, dựng từ cột ký và trangthai_duyet. Khi không duyệt, cấp ký cao nhất là cấp từ chối.</summary>
    public IReadOnlyList<PheDuyet> PheDuyets
    {
        get
        {
            var ds = new List<PheDuyet>();
            foreach (var cap in new[] { CapDonVi.DaiDoi, CapDonVi.TieuDoan, CapDonVi.HocVien })
            {
                var ky = ChuKy(cap);
                if (!string.IsNullOrEmpty(ky))
                {
                    ds.Add(new PheDuyet(cap, ky, KetQuaDuyet.DongY));
                }
            }
            if (TrangThaiDuyet == TrangThaiDuyet.KhongDuyet && ds.Count > 0)
            {
                ds[^1] = ds[^1] with { KetQua = KetQuaDuyet.TuChoi };
            }
            return ds;
        }
    }

    /// <summary>Bảng và khóa bản ghi gốc mang trạng thái duyệt (dùng khi ghi, tra nhật ký). Thi ngoại ngữ duyệt theo công văn.</summary>
    public (string Bang, string Khoa) BanGhiDuyet => LoaiDon switch
    {
        LoaiDon.RaNgoai => ("RANGOAI", RaNgoai!.MaRaNgoai.ToString()),
        LoaiDon.TranhThu => ("TRANHTHU", TranhThu!.SoGiayNp),
        _ => ("THINGOAINGU", ThiNgoaiNgu!.SoCongVan)
    };

    public static string KhoaRaNgoai(int ma) => "R" + ma;
    public static string KhoaTranhThu(string soGiayNp) => "T" + soGiayNp;
    /// <summary>Khóa đơn thi ngoại ngữ mã hóa base64url vì số công văn có thể chứa dấu "/".</summary>
    public static string KhoaThiNgoaiNgu(string soCongVan, string maHv) =>
        "N" + Microsoft.AspNetCore.WebUtilities.WebEncoders.Base64UrlEncode(System.Text.Encoding.UTF8.GetBytes(soCongVan + "|" + maHv));

    public static DangKy Tu(RaNgoai r) => new()
    {
        MaDk = KhoaRaNgoai(r.MaRaNgoai), LoaiDon = LoaiDon.RaNgoai, MaHv = r.MaHv, HocVien = r.HocVien, NgayLap = r.NgayDk,
        TgDi = r.TgRa, TgVe = r.TgVao, NoiDen = r.DiaDiem, LyDo = r.LyDo, TrangThaiDuyet = r.TrangThaiDuyet, MaNd = r.MaNd, TenNd = r.TenNd,
        RaNgoai = r
    };

    public static DangKy Tu(TranhThu t, KhuVuc khuVuc) => new()
    {
        MaDk = KhoaTranhThu(t.SoGiayNp), LoaiDon = LoaiDon.TranhThu, MaHv = t.MaHv, HocVien = t.HocVien, NgayLap = t.NgayLap,
        TgDi = t.TgNghi, TgVe = t.TgTraPhep, NoiDen = t.DiaDiem, LyDo = t.LyDo, TrangThaiDuyet = t.TrangThaiDuyet, MaNd = t.MaNd, TenNd = t.TenNd,
        KhuVuc = khuVuc, TranhThu = t
    };

    public static DangKy Tu(CtThiNgoaiNgu c) => new()
    {
        MaDk = KhoaThiNgoaiNgu(c.SoCongVan, c.MaHv), LoaiDon = LoaiDon.ThiNgoaiNgu, MaHv = c.MaHv, HocVien = c.HocVien,
        NgayLap = c.CongVan?.NgayQd.ToDateTime(TimeOnly.MinValue) ?? c.TgDi, TgDi = c.TgDi, TgVe = c.TgVe, NoiDen = c.DiaDiem,
        LyDo = "Thi chứng chỉ ngoại ngữ theo công văn số " + c.SoCongVan,
        TrangThaiDuyet = c.CongVan?.TrangThaiDuyet ?? TrangThaiDuyet.Nhap, MaNd = c.CongVan?.MaNd ?? 0, TenNd = c.CongVan?.TenNd ?? string.Empty,
        ThiNgoaiNgu = c
    };
}

/// <summary>Quyết định của một cấp (không phải bảng): suy ra từ cột ký của RANGOAI, TRANHTHU, THINGOAINGU.</summary>
public sealed record PheDuyet(CapDonVi Cap, string NguoiKy, KetQuaDuyet KetQua);
