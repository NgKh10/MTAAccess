using System.Text;
using Microsoft.AspNetCore.WebUtilities;
using MTAAccess.Web.Models.NghiepVu;
using MTAAccess.Web.Services.Interfaces;

namespace MTAAccess.Web.Services.Implementations;

public sealed class DangKyTruyVanService : IDangKyTruyVanService
{
    private readonly ApplicationDbContext _db;
    private readonly IPhamViService _phamVi;
    private readonly TimeProvider _clock;

    public DangKyTruyVanService(ApplicationDbContext db, IPhamViService phamVi, TimeProvider clock)
    {
        _db = db;
        _phamVi = phamVi;
        _clock = clock;
    }

    public DateTime Now => ThoiGian.CatGiay(_clock.GetLocalNow().DateTime);

    private static (string SoCongVan, string MaHv)? GiaiMaNgoaiNgu(string ma)
    {
        try
        {
            var s = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(ma[1..]));
            var i = s.LastIndexOf('|');
            return i > 0 ? (s[..i], s[(i + 1)..]) : null;
        }
        catch (FormatException)
        {
            return null;
        }
    }

    private async Task<List<DangKy>> NapAsync(IQueryable<RaNgoai> rq, IQueryable<TranhThu> tq, IQueryable<CtThiNgoaiNgu> nq)
    {
        var rs = await rq.AsNoTracking().Include(r => r.HocVien).ThenInclude(h => h!.CapBac).ToListAsync();
        var ts = await tq.AsNoTracking().Include(t => t.HocVien).ThenInclude(h => h!.CapBac).ToListAsync();
        var ns = await nq.AsNoTracking().Include(n => n.CongVan).Include(n => n.HocVien).ThenInclude(h => h!.CapBac).ToListAsync();

        var rIds = rs.Select(r => r.MaRaNgoai).ToList();
        var tIds = ts.Select(t => t.SoGiayNp).ToList();
        var caps = new List<CapPhatGiay>();
        if (rIds.Count > 0)
        {
            caps.AddRange(await _db.CapPhatGiays.AsNoTracking().Include(c => c.GiayRaVao).Where(c => c.MaRaNgoai != null && rIds.Contains(c.MaRaNgoai.Value)).ToListAsync());
        }
        if (tIds.Count > 0)
        {
            caps.AddRange(await _db.CapPhatGiays.AsNoTracking().Include(c => c.GiayRaVao).Where(c => c.SoGiayNp != null && tIds.Contains(c.SoGiayNp)).ToListAsync());
        }
        var capIds = caps.Select(c => c.MaLanCap).ToList();
        var cvs = ns.Select(n => n.SoCongVan).Distinct().ToList();
        var luots = new List<LuotRaVao>();
        if (capIds.Count > 0)
        {
            luots.AddRange(await _db.LuotRaVaos.AsNoTracking().Where(l => l.MaLanCap != null && capIds.Contains(l.MaLanCap.Value)).ToListAsync());
        }
        if (cvs.Count > 0)
        {
            luots.AddRange(await _db.LuotRaVaos.AsNoTracking().Where(l => l.SoCongVan != null && cvs.Contains(l.SoCongVan)).ToListAsync());
        }
        var capTheoR = caps.Where(c => c.MaRaNgoai != null).ToLookup(c => c.MaRaNgoai!.Value);
        var capTheoT = caps.Where(c => c.SoGiayNp != null).ToLookup(c => c.SoGiayNp!);
        var luotTheoCap = luots.Where(l => l.MaLanCap != null).ToLookup(l => l.MaLanCap!.Value);
        var luotTheoCv = luots.Where(l => l.SoCongVan != null).ToLookup(l => (l.SoCongVan!, l.MaHv));

        List<LuotRaVao> LuotCua(List<CapPhatGiay> cs)
        {
            // Lượt ra vào của lần cấp gần nhất (lần cấp cũ đã thu không còn hiệu lực).
            var cuoi = cs.OrderByDescending(c => c.MaLanCap).FirstOrDefault();
            return cuoi == null ? new List<LuotRaVao>() : luotTheoCap[cuoi.MaLanCap].ToList();
        }

        var kq = new List<DangKy>(rs.Count + ts.Count + ns.Count);
        foreach (var r in rs)
        {
            var d = DangKy.Tu(r);
            d.CapGiays = capTheoR[r.MaRaNgoai].ToList();
            d.LuotRaVaos = LuotCua(d.CapGiays);
            kq.Add(d);
        }
        foreach (var t in ts)
        {
            var d = DangKy.Tu(t, TinhThanhService.KhuVucTheoDiaDiem(t.DiaDiem));
            d.CapGiays = capTheoT[t.SoGiayNp].ToList();
            d.LuotRaVaos = LuotCua(d.CapGiays);
            kq.Add(d);
        }
        foreach (var n in ns)
        {
            var d = DangKy.Tu(n);
            d.LuotRaVaos = luotTheoCv[(n.SoCongVan, n.MaHv)].ToList();
            kq.Add(d);
        }
        return kq;
    }

    private async Task<List<DangKyInfo>> TheoLopAsync(IReadOnlyCollection<string>? lops, Func<DangKy, bool>? loc)
    {
        IQueryable<RaNgoai> rq = _db.RaNgoais;
        IQueryable<TranhThu> tq = _db.TranhThus;
        IQueryable<CtThiNgoaiNgu> nq = _db.CtThiNgoaiNgus;
        if (lops != null)
        {
            rq = rq.Where(r => lops.Contains(r.HocVien!.MaLop));
            tq = tq.Where(t => lops.Contains(t.HocVien!.MaLop));
            nq = nq.Where(n => lops.Contains(n.HocVien!.MaLop));
        }
        var ds = await NapAsync(rq, tq, nq);
        var now = Now;
        return ds.Where(d => loc == null || loc(d)).Select(d => TrangThaiDangKyCalculator.Tinh(d, now)).ToList();
    }

    public async Task<List<DangKyInfo>> TrongPhamViAsync(Func<DangKy, bool>? loc = null) =>
        await TheoLopAsync(await _phamVi.LopCuaToiAsync(), loc);

    public Task<List<DangKyInfo>> TatCaAsync(Func<DangKy, bool>? loc = null) => TheoLopAsync(null, loc);

    public async Task<DangKyInfo?> MotAsync(string? maDk, bool kiemTraPhamVi = true)
    {
        if (string.IsNullOrEmpty(maDk) || maDk.Length < 2)
        {
            return null;
        }
        List<DangKy> ds;
        switch (maDk[0])
        {
            case 'R' when int.TryParse(maDk[1..], out var id):
                ds = await NapAsync(_db.RaNgoais.Where(r => r.MaRaNgoai == id), _db.TranhThus.Where(_ => false), _db.CtThiNgoaiNgus.Where(_ => false));
                break;
            case 'T':
                var so = maDk[1..];
                ds = await NapAsync(_db.RaNgoais.Where(_ => false), _db.TranhThus.Where(t => t.SoGiayNp == so), _db.CtThiNgoaiNgus.Where(_ => false));
                break;
            case 'N' when GiaiMaNgoaiNgu(maDk) is { } k:
                ds = await NapAsync(_db.RaNgoais.Where(_ => false), _db.TranhThus.Where(_ => false),
                    _db.CtThiNgoaiNgus.Where(n => n.SoCongVan == k.SoCongVan && n.MaHv == k.MaHv));
                break;
            default:
                return null;
        }
        var dk = ds.FirstOrDefault();
        if (dk == null)
        {
            return null;
        }
        if (kiemTraPhamVi && !(await _phamVi.LopCuaToiAsync()).Contains(dk.HocVien!.MaLop))
        {
            return null;
        }
        return TrangThaiDangKyCalculator.Tinh(dk, Now);
    }

    public DangKyInfo Tinh(DangKy dk) => TrangThaiDangKyCalculator.Tinh(dk, Now);

    public async Task NapLyDoTuChoiAsync(IEnumerable<DangKyInfo> ds)
    {
        var tuChoi = ds.Where(i => i.TrangThai == TrangThaiDangKy.KhongDuyet).ToList();
        if (tuChoi.Count == 0)
        {
            return;
        }
        var khoa = tuChoi.Select(i => i.DangKy.BanGhiDuyet.Khoa).Distinct().ToList();
        var nk = await _db.NhatKys.AsNoTracking()
            .Where(n => n.HanhDong == "Không duyệt" && n.KhoaBanGhi != null && khoa.Contains(n.KhoaBanGhi))
            .OrderByDescending(n => n.MaNk).Select(n => new { n.BangTacDong, n.KhoaBanGhi, n.GiaTriMoi }).ToListAsync();
        foreach (var i in tuChoi)
        {
            var (bang, k) = i.DangKy.BanGhiDuyet;
            i.LyDoTuChoi = NhatKyService.LyDoCua(nk.FirstOrDefault(n => n.BangTacDong == bang && n.KhoaBanGhi == k)?.GiaTriMoi);
        }
    }

    public async Task GhiDuyetAsync(DangKy dk, CapDonVi cap, string nguoiKy, TrangThaiDuyet trangThaiMoi)
    {
        switch (dk.LoaiDon)
        {
            case LoaiDon.RaNgoai:
            {
                var r = await _db.RaNgoais.FirstAsync(x => x.MaRaNgoai == dk.RaNgoai!.MaRaNgoai);
                if (cap == CapDonVi.DaiDoi) r.ChC = nguoiKy; else r.ChTieuDoan = nguoiKy;
                r.TrangThaiDuyet = trangThaiMoi;
                break;
            }
            case LoaiDon.TranhThu:
            {
                var t = await _db.TranhThus.FirstAsync(x => x.SoGiayNp == dk.TranhThu!.SoGiayNp);
                switch (cap)
                {
                    case CapDonVi.DaiDoi: t.ChPheDuyet = nguoiKy; break;
                    case CapDonVi.TieuDoan: t.ChD = nguoiKy; break;
                    default: t.ThuTruongHv = nguoiKy; break;
                }
                t.TrangThaiDuyet = trangThaiMoi;
                break;
            }
            default:
            {
                // Thi ngoại ngữ duyệt theo cả công văn.
                var cv = await _db.ThiNgoaiNgus.FirstAsync(x => x.SoCongVan == dk.ThiNgoaiNgu!.SoCongVan);
                if (cap == CapDonVi.TieuDoan) cv.ChiHuyD = nguoiKy; else cv.ThuTruongHocVien = nguoiKy;
                cv.TrangThaiDuyet = trangThaiMoi;
                break;
            }
        }
    }
}
