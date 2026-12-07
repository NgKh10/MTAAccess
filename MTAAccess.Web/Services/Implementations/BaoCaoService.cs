using MTAAccess.Web.Models.NghiepVu;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Services.Implementations;

public sealed class BaoCaoService : IBaoCaoService
{
    private readonly ApplicationDbContext _db;
    private readonly INguoiDungHienTai _user;
    private readonly IPhamViService _phamVi;
    private readonly IDangKyTruyVanService _truyVan;
    private readonly INhatKyService _nhatKy;
    private readonly IQuyTacService _quyTac;

    public BaoCaoService(ApplicationDbContext db, INguoiDungHienTai user, IPhamViService phamVi, IDangKyTruyVanService truyVan, INhatKyService nhatKy, IQuyTacService quyTac)
    {
        _quyTac = quyTac;
        _db = db;
        _user = user;
        _phamVi = phamVi;
        _truyVan = truyVan;
        _nhatKy = nhatKy;
    }

    public async Task<BaoCaoViewModel> LapAsync(string tab, DateOnly? tuNgay, DateOnly? denNgay, bool ghiNhatKyIn = false)
    {
        var bc = await LapNoiBoAsync(tab, tuNgay, denNgay);
        if (ghiNhatKyIn)
        {
            await _nhatKy.GhiNgayAsync("In báo cáo", "BAOCAO", bc.Tab, null, new { bc.TuNgay, bc.DenNgay });
        }
        return bc;
    }

    private async Task<BaoCaoViewModel> LapNoiBoAsync(string tab, DateOnly? tuNgay, DateOnly? denNgay)
    {
        tab = BaoCaoViewModel.CacTieuDe.ContainsKey(tab) ? tab : "dv";
        var now = _truyVan.Now;
        var tu = tuNgay ?? DateOnly.FromDateTime(now.AddDays(-30));
        var den = denNgay ?? DateOnly.FromDateTime(now);
        if (den < tu)
        {
            (tu, den) = (den, tu);
        }
        var a = tu.ToDateTime(TimeOnly.MinValue);
        var b = den.ToDateTime(TimeOnly.MinValue).AddDays(1);
        var cay = await _phamVi.CayAsync();
        var lops = await _phamVi.LopCuaToiAsync();
        var vm = new BaoCaoViewModel { Tab = tab, TuNgay = tu, DenNgay = den, TieuDe = BaoCaoViewModel.CacTieuDe[tab], NguoiLap = _user.TenDangNhap, TenDonVi = _user.TenDonVi, NgayLap = now };

        if (tab is "dv" or "loai")
        {
            var dks = (await _truyVan.TrongPhamViAsync(d => d.TgDi >= a && d.TgDi < b)).Where(i => i.TrangThai != TrangThaiDangKy.Nhap).ToList();
            if (tab == "loai")
            {
                var loai = LoaiRaNgoai.TatCa;
                return With(vm, theoLoai: loai.Select(l => new DongBaoCaoLoai(l.TenLoai, l.CapDuyet.Ten(), ChiSoRaVao.Tu(dks.Where(i => i.DangKy.MaLoai == l.MaLoai).ToList()))).ToList(),
                    tongLoai: ChiSoRaVao.Tu(dks));
            }
            var quanSo = await _db.HocViens.Where(h => lops.Contains(h.MaLop)).GroupBy(h => h.MaLop).Select(g => new { g.Key, N = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.N);
            var vp = await _db.ViPhams.Where(v => v.Tg >= a && v.Tg < b && lops.Contains(v.HocVien!.MaLop)).GroupBy(v => v.HocVien!.MaLop).Select(g => new { g.Key, N = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.N);
            var dong = lops.Select(l => new DongBaoCaoDonVi(cay.Ten(l), cay.TenDaiDoi(l), quanSo.GetValueOrDefault(l), ChiSoRaVao.Tu(dks.Where(i => i.MaLop == l).ToList()), vp.GetValueOrDefault(l))).ToList();
            return With(vm, theoDonVi: dong, tongDonVi: new DongBaoCaoDonVi("Tổng cộng", string.Empty, dong.Sum(d => d.QuanSo), ChiSoRaVao.Tu(dks), dong.Sum(d => d.ViPham)));
        }
        if (tab == "vp")
        {
            var vps = await _db.ViPhams.AsNoTracking().Include(v => v.HocVien)
                .Where(v => v.Tg >= a && v.Tg < b && lops.Contains(v.HocVien!.MaLop)).ToListAsync();
            var dong = vps.GroupBy(v => v.MaHv).OrderByDescending(g => g.Count()).ThenBy(g => g.Key).Select(g =>
            {
                var h = g.First().HocVien!;
                return new DongBaoCaoViPham(h.MaHv, h.HoTen, cay.Ten(h.MaLop), cay.TenDaiDoi(h.MaLop), g.Count(), g.Count(v => v.TenViPham == TenViPham.VeMuon),
                    string.Join("; ", g.Select(v => v.TenViPham).Distinct()), g.Count(v => v.MucDo == MucDoViPham.NghiemTrong));
            }).ToList();
            return With(vm, viPham: dong);
        }
        var dds = cay.CacDaiDoi().Where(d => cay.ThuocVe(d.MaDv, _user.MaDonVi) || cay.DaiDoiCua(_user.MaDonVi)?.MaDv == d.MaDv).ToList();
        var ddIds = dds.Select(d => d.MaDv).ToList();
        var giay = await _db.GiayRaVaos.AsNoTracking().Where(g => ddIds.Contains(g.MaDv)).ToListAsync();
        var cap = await _db.CapPhatGiays.AsNoTracking().Where(c => c.TgCap >= a && c.TgCap < b && ddIds.Contains(c.GiayRaVao!.MaDv)).ToListAsync();
        var dongGiay = new List<DongBaoCaoGiay>();
        foreach (var dd in dds)
        {
            var gs = giay.Where(g => g.MaDv == dd.MaDv).ToList();
            var dm = await _quyTac.DinhMucVeAsync(dd.MaDv);
            var ids = gs.Select(g => g.SoGiay).ToHashSet();
            var cs = cap.Where(c => ids.Contains(c.SoGiay)).ToList();
            dongGiay.Add(new DongBaoCaoGiay(dd.TenDv, dm.DinhMuc, gs.Count(g => g.TrangThai != TrangThaiGiay.Huy), gs.Count(g => g.TrangThai == TrangThaiGiay.TrongKho),
                gs.Count(g => g.TrangThai == TrangThaiGiay.DangCap), cs.Count, cs.Count(c => c.TgThu != null), gs.Count(g => g.TrangThai == TrangThaiGiay.Mat)));
        }
        return With(vm, giay: dongGiay);
    }

    private static BaoCaoViewModel With(BaoCaoViewModel v, IReadOnlyList<DongBaoCaoDonVi>? theoDonVi = null, DongBaoCaoDonVi? tongDonVi = null,
        IReadOnlyList<DongBaoCaoLoai>? theoLoai = null, ChiSoRaVao? tongLoai = null, IReadOnlyList<DongBaoCaoViPham>? viPham = null, IReadOnlyList<DongBaoCaoGiay>? giay = null) => new()
    {
        Tab = v.Tab, TuNgay = v.TuNgay, DenNgay = v.DenNgay, TieuDe = v.TieuDe, NguoiLap = v.NguoiLap, TenDonVi = v.TenDonVi, NgayLap = v.NgayLap,
        TheoDonVi = theoDonVi ?? v.TheoDonVi, TongDonVi = tongDonVi ?? v.TongDonVi, TheoLoai = theoLoai ?? v.TheoLoai, TongLoai = tongLoai ?? v.TongLoai,
        ViPham = viPham ?? v.ViPham, Giay = giay ?? v.Giay
    };

    public async Task<(byte[] Noi, string TenTep)> XuatCsvAsync(string tab, DateOnly? tuNgay, DateOnly? denNgay)
    {
        var bc = await LapAsync(tab, tuNgay, denNgay);
        string[] headStat = ["Đăng ký", "Được duyệt", "Không duyệt", "Thực tế ra", "Về đúng giờ", "Về muộn", "Tỷ lệ thực hiện (%)"];
        object?[] Stat(ChiSoRaVao c) => [c.DangKy, c.DuocDuyet, c.KhongDuyet, c.ThucTeRa, c.VeDungGio, c.VeMuon, c.TyLeThucHien];
        byte[] noi = bc.Tab switch
        {
            "loai" => TepCsv.Tao(["Loại ra ngoài", "Cấp duyệt", .. headStat],
                bc.TheoLoai.Select(d => new object?[] { d.TenLoai, d.CapDuyet }.Concat(Stat(d.ChiSo)))
                    .Append(new object?[] { "Tổng cộng", "" }.Concat(Stat(bc.TongLoai!)))),
            "vp" => TepCsv.Tao(["Mã HV", "Họ tên", "Lớp", "Đại đội", "Số vi phạm", "Về muộn", "Các lỗi", "Nghiêm trọng"],
                bc.ViPham.Select(d => new object?[] { d.MaHv, d.HoTen, d.TenLop, d.TenDaiDoi, d.SoViPham, d.VeMuon, d.CacLoi, d.NghiemTrong })),
            "giay" => TepCsv.Tao(["Đại đội", "Định mức", "Tổng số vé", "Trong tủ", "Đang phát", "Lượt phát trong kỳ", "Đã thu hồi", "Mất"],
                bc.Giay.Select(d => new object?[] { d.TenDaiDoi, d.DinhMuc, d.TongSo, d.TrongKho, d.DangCap, d.LuotCap, d.DaThuHoi, d.Mat })),
            _ => TepCsv.Tao(["Lớp", "Đại đội", "Quân số", .. headStat, "Vi phạm"],
                bc.TheoDonVi.Append(bc.TongDonVi!).Select(d => new object?[] { d.TenLop, d.TenDaiDoi, d.QuanSo }.Concat(Stat(d.ChiSo)).Append(d.ViPham)))
        };
        await _nhatKy.GhiNgayAsync("Xuất dữ liệu", "BAOCAO", bc.Tab, null, new { bc.TuNgay, bc.DenNgay });
        return (noi, $"bao_cao_{bc.Tab}_{bc.TuNgay:yyyyMMdd}_{bc.DenNgay:yyyyMMdd}.csv");
    }
}
