using MTAAccess.Web.Extensions;
using MTAAccess.Web.Models.NghiepVu;
using MTAAccess.Web.Services.Interfaces;

namespace MTAAccess.Web.Services.Implementations;

public sealed class QuyTacService : IQuyTacService
{
    private static readonly TrangThaiDangKy[] KhongTinh = [TrangThaiDangKy.Nhap, TrangThaiDangKy.KhongDuyet];

    private readonly ApplicationDbContext _db;
    private readonly IDangKyTruyVanService _truyVan;
    private readonly IPhamViService _phamVi;
    private readonly QuyDinh _quyDinh;

    public QuyTacService(ApplicationDbContext db, IDangKyTruyVanService truyVan, IPhamViService phamVi, QuyDinh quyDinh)
    {
        _db = db;
        _truyVan = truyVan;
        _phamVi = phamVi;
        _quyDinh = quyDinh;
    }

    public QuyDinh QuyDinh => _quyDinh;

    public Task<IReadOnlyDictionary<string, int>> ThamSoAsync() => Task.FromResult<IReadOnlyDictionary<string, int>>(_quyDinh.ThamSo);

    public Task<int> SoViPhamTrongAsync(string maHv, int soNgay, DateTime moc, string? tenViPham = null)
    {
        var tu = moc.AddDays(-soNgay);
        return _db.ViPhams.CountAsync(v => v.MaHv == maHv && v.Tg >= tu && v.Tg <= moc && (tenViPham == null || v.TenViPham == tenViPham));
    }

    public byte NamThu(int? namNhapHoc, DateTime ngay)
    {
        if (namNhapHoc is not { } nam)
        {
            return 0;
        }
        var n = ngay.Year - nam + (ngay.Month >= _quyDinh.ThangLenNam ? 1 : 0);
        return (byte)Math.Clamp(n, 0, 5);
    }

    public Task<decimal> TyLeVeAsync(byte namThu) => Task.FromResult(_quyDinh.TyLeCua(namThu));

    private static int Floor(int quanSo, decimal tyLe) => (int)Math.Floor(quanSo * tyLe / 100m);

    /// <summary>Năm học dùng để tính tỷ lệ: năm nhập học khai báo cho lớp, nếu lớp chưa có thì lấy của đại đội (cấu hình QuyDinh:NamNhapHoc).</summary>
    private async Task<byte> NamThuCuaAsync(string maDv)
    {
        var cay = await _phamVi.CayAsync();
        var dv = cay.Tim(maDv);
        if (dv == null)
        {
            return 0;
        }
        int? nam = _quyDinh.NamNhapHoc.TryGetValue(dv.MaDv, out var n) ? n : null;
        if (nam == null && dv.CapDv == CapDonVi.Lop && cay.DaiDoiCua(maDv) is { } dd && _quyDinh.NamNhapHoc.TryGetValue(dd.MaDv, out var m))
        {
            nam = m;
        }
        return NamThu(nam, _truyVan.Now);
    }

    public async Task<ChiTieuVe> ChiTieuLopAsync(string maLop, DateOnly ngay, string? truMaDk = null)
    {
        var quanSo = await _db.HocViens.CountAsync(h => h.MaLop == maLop);
        var namThu = await NamThuCuaAsync(maLop);
        var tyLe = await TyLeVeAsync(namThu);
        var dau = ngay.ToDateTime(TimeOnly.MinValue);
        var cuoi = dau.AddDays(1);
        var ma = truMaDk ?? string.Empty;
        // Đơn dùng vé (ra ngoài, tranh thủ) của lớp có mặt ở ngoài trong ngày đó; tính cả đơn trong danh sách nháp đang lập.
        var ds = await _truyVan.TatCaAsync(d => d.LoaiDon != LoaiDon.ThiNgoaiNgu && d.HocVien!.MaLop == maLop && d.MaDk != ma && d.TgDi < cuoi && d.TgVe > dau);
        var daDung = ds.Count(i => i.TrangThai is not (TrangThaiDangKy.KhongDuyet or TrangThaiDangKy.KhongRa));
        return new ChiTieuVe(quanSo, namThu, tyLe, Floor(quanSo, tyLe), daDung);
    }

    public async Task<DinhMucVe> DinhMucVeAsync(string maDaiDoi)
    {
        var cay = await _phamVi.CayAsync();
        var lops = cay.LopTrong(maDaiDoi);
        var quanSo = await _db.HocViens.CountAsync(h => lops.Contains(h.MaLop));
        var namThu = await NamThuCuaAsync(maDaiDoi);
        var tyLe = await TyLeVeAsync(namThu);
        var ves = await _db.GiayRaVaos.AsNoTracking().Where(g => g.MaDv == maDaiDoi && (g.TrangThai == TrangThaiGiay.TrongKho || g.TrangThai == TrangThaiGiay.DangCap))
            .Select(g => g.TrangThai).ToListAsync();
        return new DinhMucVe(maDaiDoi, cay.Ten(maDaiDoi), quanSo, namThu, tyLe, Floor(quanSo, tyLe), ves.Count,
            ves.Count(t => t == TrangThaiGiay.TrongKho), ves.Count(t => t == TrangThaiGiay.DangCap));
    }

    public async Task<KhungGio?> KhungGioAsync(string maLop, LoaiDon loai, byte thu)
    {
        var cay = await _phamVi.CayAsync();
        var dd = cay.DaiDoiCua(maLop)?.MaDv;
        var kgs = _quyDinh.CacKhungGio().Where(k => k.LoaiDon == loai && k.Thu == thu && (k.MaDv == null || k.MaDv == dd)).ToList();
        return kgs.FirstOrDefault(k => k.MaDv != null) ?? kgs.FirstOrDefault();
    }

    /// <summary>Thứ dùng để tra khung giờ: ra ngoài ngày nghỉ rơi vào ngày thường (ngày lễ) áp giờ thứ Bảy.</summary>
    private static byte ThuTraCuu(DangKy dk, DateTime ngay) =>
        dk.MaLoai == MaLoaiRaNgoai.NgayNghi && KhungGio.ThuCua(ngay) < 7 ? (byte)7 : KhungGio.ThuCua(ngay);

    public async Task<DangKy?> TrungThoiGianAsync(DangKy dk)
    {
        var ds = await _truyVan.TatCaAsync(d => d.MaHv == dk.MaHv && d.MaDk != dk.MaDk && d.TgDi < dk.TgVe && dk.TgDi < d.TgVe);
        return ds.FirstOrDefault(i => i.TrangThai != TrangThaiDangKy.KhongDuyet)?.DangKy;
    }

    private async Task<int> SoLanTranhThuTrongThangAsync(DangKy dk)
    {
        var dau = new DateTime(dk.TgDi.Year, dk.TgDi.Month, 1);
        var cuoi = dau.AddMonths(1);
        var ds = await _truyVan.TatCaAsync(d => d.MaHv == dk.MaHv && d.MaDk != dk.MaDk && d.LoaiDon == LoaiDon.TranhThu && d.TgDi >= dau && d.TgDi < cuoi);
        return ds.Count(i => !KhongTinh.Contains(i.TrangThai));
    }

    /// <summary>Kiểm tra điều kiện một đơn trước khi lưu hoặc gửi.</summary>
    public async Task<KiemTraDangKy> KiemTraAsync(DangKy dk)
    {
        var loi = new List<string>();
        var canhBao = new List<string>();
        var hv = await _db.HocViens.AsNoTracking().FirstOrDefaultAsync(h => h.MaHv == dk.MaHv);
        if (hv == null || string.IsNullOrWhiteSpace(dk.NoiDen) || string.IsNullOrWhiteSpace(dk.LyDo) || dk.TgDi == default || dk.TgVe == default)
        {
            loi.Add("Chưa nhập đủ thông tin bắt buộc.");
            return new KiemTraDangKy(loi, canhBao);
        }
        var loai = dk.LoaiRaNgoai;
        var now = _truyVan.Now;
        if (dk.TgVe <= dk.TgDi)
        {
            loi.Add("Thời gian về phải sau thời gian đi.");
        }
        if (dk.TgDi < now)
        {
            loi.Add("Thời gian đi đã qua.");
        }
        var cuoiTuan = dk.TgDi.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
        if (dk.MaLoai == MaLoaiRaNgoai.NgayNghi && !cuoiTuan)
        {
            canhBao.Add("Ngày đi không phải thứ Bảy, Chủ nhật. Nếu là ngày lễ thì bỏ qua cảnh báo này.");
        }
        if (dk.MaLoai is MaLoaiRaNgoai.GioNghi or MaLoaiRaNgoai.NgoaiNgu && cuoiTuan)
        {
            loi.Add("Loại này chỉ áp dụng cho ngày hành chính.");
        }
        if (MaLoaiRaNgoai.TrongNgay(dk.MaLoai) && dk.TgDi.Date != dk.TgVe.Date)
        {
            loi.Add("Ra ngoài trong ngày phải về trong ngày.");
        }
        if (loai.LoaiDon != LoaiDon.ThiNgoaiNgu)
        {
            var kgDi = await KhungGioAsync(hv.MaLop, loai.LoaiDon, ThuTraCuu(dk, dk.TgDi));
            var kgVe = await KhungGioAsync(hv.MaLop, loai.LoaiDon, ThuTraCuu(dk, dk.TgVe));
            if (kgDi != null && TimeOnly.FromDateTime(dk.TgDi) < kgDi.GioRa)
            {
                loi.Add($"{loai.TenLoai}: {KhungGio.TenThu(kgDi.Thu)} không được ra trước {kgDi.GioRa:HH\\:mm}.");
            }
            if (kgVe != null && TimeOnly.FromDateTime(dk.TgVe) > kgVe.GioVao)
            {
                var cua = kgVe.MaDv == null ? "theo giờ Học viện" : "theo giờ của đại đội";
                loi.Add($"{loai.TenLoai}: {KhungGio.TenThu(kgVe.Thu)} phải có mặt ở đại đội trước {kgVe.GioVao:HH\\:mm} ({cua}).");
            }
        }
        var trung = await TrungThoiGianAsync(dk);
        if (trung != null)
        {
            loi.Add($"Trùng thời gian với đơn khác của học viên ({trung.LoaiRaNgoai.TenLoai}, {ThoiGian.NgayGio(trung.TgDi)}).");
        }
        if (loai.GioiHanThang.HasValue)
        {
            var n = await SoLanTranhThuTrongThangAsync(dk);
            if (n >= loai.GioiHanThang.Value)
            {
                loi.Add($"Đã tranh thủ {n} lần trong tháng, vượt giới hạn {loai.GioiHanThang} lần.");
            }
        }
        if (MaLoaiRaNgoai.DungVe(dk.MaLoai))
        {
            for (var ngay = DateOnly.FromDateTime(dk.TgDi); ngay <= DateOnly.FromDateTime(dk.TgVe); ngay = ngay.AddDays(1))
            {
                var ct = await ChiTieuLopAsync(hv.MaLop, ngay, dk.MaDk);
                if (ct.DaDung >= ct.GioiHan)
                {
                    loi.Add($"Ngày {ngay:dd/MM}: lớp đã dùng hết chỉ tiêu {ct.GioiHan} người (quân số {ct.QuanSo} × {ct.TyLe:0.#}%, năm thứ {ct.NamThu}).");
                    break;
                }
            }
        }
        var vp = await SoViPhamTrongAsync(dk.MaHv, 30, now);
        if (vp > 0)
        {
            canhBao.Add($"Học viên có {vp} vi phạm trong 30 ngày gần nhất.");
        }
        return new KiemTraDangKy(loi, canhBao);
    }

    /// <summary>Đề xuất cho người xét duyệt, dựa trên vi phạm, số lần tranh thủ trong tháng, chỉ tiêu và trùng thời gian.</summary>
    public async Task<DeXuat> DeXuatAsync(DangKy dk)
    {
        var p = await ThamSoAsync();
        var canCu = new List<string>();
        var muc = MucDeXuat.DeNghiDuyet;
        var now = _truyVan.Now;
        var moc = dk.TgDi < now ? dk.TgDi : now;
        var vp = await SoViPhamTrongAsync(dk.MaHv, 30, moc);
        if (vp >= p.GetValueOrDefault(MaThamSo.SoViPham30Ngay, 2))
        {
            muc = MucDeXuat.KhongDeNghi;
            canCu.Add($"{vp} vi phạm trong 30 ngày");
        }
        else if (vp > 0)
        {
            muc = Max(muc, MucDeXuat.CanNhac);
            canCu.Add($"{vp} vi phạm trong 30 ngày");
        }
        var veMuon = await SoViPhamTrongAsync(dk.MaHv, 60, now, TenViPham.VeMuon);
        if (veMuon >= p.GetValueOrDefault(MaThamSo.SoLanVeMuon60Ngay, 2))
        {
            muc = Max(muc, MucDeXuat.CanNhac);
            canCu.Add($"về muộn {veMuon} lần trong 60 ngày");
        }
        var loai = dk.LoaiRaNgoai;
        if (loai.GioiHanThang.HasValue)
        {
            var n = await SoLanTranhThuTrongThangAsync(dk);
            if (n >= loai.GioiHanThang.Value)
            {
                muc = MucDeXuat.KhongDeNghi;
                canCu.Add($"đã tranh thủ {n} lần trong tháng");
            }
        }
        if (MaLoaiRaNgoai.DungVe(dk.MaLoai))
        {
            var maLop = dk.HocVien?.MaLop ?? await _db.HocViens.Where(h => h.MaHv == dk.MaHv).Select(h => h.MaLop).FirstAsync();
            var ct = await ChiTieuLopAsync(maLop, DateOnly.FromDateTime(dk.TgDi), dk.MaDk);
            if (ct.DaDung >= ct.GioiHan)
            {
                muc = Max(muc, MucDeXuat.CanNhac);
                canCu.Add($"chỉ tiêu lớp trong ngày đã dùng {ct.DaDung}/{ct.GioiHan}");
            }
        }
        if (await TrungThoiGianAsync(dk) != null)
        {
            muc = MucDeXuat.KhongDeNghi;
            canCu.Add("trùng thời gian với đơn khác");
        }
        return new DeXuat(muc, canCu);
    }

    public async Task<Dictionary<string, DeXuat>> DeXuatNhieuAsync(IEnumerable<DangKy> dks)
    {
        var kq = new Dictionary<string, DeXuat>();
        foreach (var dk in dks)
        {
            kq[dk.MaDk] = await DeXuatAsync(dk);
        }
        return kq;
    }

    private static MucDeXuat Max(MucDeXuat a, MucDeXuat b) => a > b ? a : b;
}
