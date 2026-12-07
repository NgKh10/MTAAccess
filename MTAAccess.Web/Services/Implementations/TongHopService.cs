using MTAAccess.Web.Models.NghiepVu;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Services.Implementations;

public sealed class TongHopService : ITongHopService
{
    private readonly ApplicationDbContext _db;
    private readonly INguoiDungHienTai _user;
    private readonly IPhamViService _phamVi;
    private readonly IDangKyTruyVanService _truyVan;
    private readonly IQuyTacService _quyTac;
    private readonly INhatKyService _nhatKy;

    public TongHopService(ApplicationDbContext db, INguoiDungHienTai user, IPhamViService phamVi, IDangKyTruyVanService truyVan, IQuyTacService quyTac, INhatKyService nhatKy)
    {
        _nhatKy = nhatKy;
        _db = db;
        _user = user;
        _phamVi = phamVi;
        _truyVan = truyVan;
        _quyTac = quyTac;
    }

    private static bool CuaTab(string tab, DangKy d) => tab == "nn" ? d.MaLoai == MaLoaiRaNgoai.NgoaiNgu : MaLoaiRaNgoai.LaTranhThu(d.MaLoai);

    private async Task<List<DangKyInfo>> ChoTrinhAsync(string tab) =>
        (await _truyVan.TrongPhamViAsync()).Where(i => CuaTab(tab, i.DangKy) && i.TrangThai is TrangThaiDangKy.ChoTieuDoan or TrangThaiDangKy.ChoHocVien).ToList();

    public async Task<TongHopIndexViewModel> TrangAsync(string tab, DateOnly? tuNgay, DateOnly? denNgay)
    {
        var cay = await _phamVi.CayAsync();
        var now = _truyVan.Now;
        var daiDoi = cay.CacDaiDoi().Where(d => cay.ThuocVe(d.MaDv, _user.MaDonVi)).ToList();
        var tenDaiDoi = cay.TatCa.Where(d => d.CapDv == CapDonVi.Lop).ToDictionary(d => d.MaDv, d => cay.TenDaiDoi(d.MaDv));
        if (tab is "tt" or "nn")
        {
            var list = await ChoTrinhAsync(tab);
            var nhom = new List<NhomTongHop>();
            foreach (var dd in daiDoi)
            {
                var dm = await _quyTac.DinhMucVeAsync(dd.MaDv);
                nhom.Add(new NhomTongHop(dd, dm, list.Where(i => cay.DaiDoiCua(i.MaLop)?.MaDv == dd.MaDv).OrderBy(i => i.DangKy.TgDi).ToList()));
            }
            var congVan = tab == "nn"
                ? await _db.ThiNgoaiNgus.AsNoTracking().Where(c => c.MaDvDeNghi == _user.MaDonVi || _user.NhomQuyen == NhomQuyenMa.QuanTri)
                    .OrderByDescending(c => c.NgayQd).Take(20).Select(c => new CongVanDong(c.SoCongVan, c.NgayQd, c.ChiTiets.Count, c.TrangThaiDuyet)).ToListAsync()
                : new List<CongVanDong>();
            var duocLap = tab == "nn" && _user.NhomQuyen == NhomQuyenMa.TieuDoan;
            var lops = await _phamVi.LopCuaToiAsync();
            return new TongHopIndexViewModel
            {
                Tab = tab, TenDonVi = _user.TenDonVi, Nhom = nhom, TenDaiDoi = tenDaiDoi, CongVan = congVan,
                DuocLapCongVan = duocLap, NgayHienTai = DateOnly.FromDateTime(now),
                CacHocVien = duocLap ? await _db.HocViens.AsNoTracking().Include(h => h.Lop).Where(h => lops.Contains(h.MaLop)).OrderBy(h => h.MaHv).ToListAsync() : Array.Empty<HocVien>(),
                NguoiKy = duocLap ? await XetDuyetService.NguoiKyGanNhatAsync(_db, _user.MaNd) : string.Empty
            };
        }
        var tu = tuNgay ?? DateOnly.FromDateTime(now.AddDays(-7));
        var den = denNgay ?? DateOnly.FromDateTime(now.AddDays(7));
        var a = tu.ToDateTime(TimeOnly.MinValue);
        var b = den.ToDateTime(TimeOnly.MinValue).AddDays(1);
        var ds = (await _truyVan.TrongPhamViAsync(d => d.TgDi >= a && d.TgDi < b))
            .Where(i => i.DaDuocDuyet).OrderBy(i => i.DangKy.TgDi).ToList();
        var theoDd = daiDoi.Select(dd =>
        {
            var l = ds.Where(i => cay.DaiDoiCua(i.MaLop)?.MaDv == dd.MaDv).ToList();
            return new DongTheoDoiDaiDoi(dd.TenDv, l.Count, l.Count(i => MaLoaiRaNgoai.LaTranhThu(i.DangKy.MaLoai)), l.Count(i => i.Ra != null),
                l.Count(i => i.PhutMuon > 0), l.Count(i => i.TrangThai == TrangThaiDangKy.QuaGio));
        }).ToList();
        return new TongHopIndexViewModel { Tab = "dd", TenDonVi = _user.TenDonVi, TuNgay = tu, DenNgay = den, TheoDaiDoi = theoDd, ChiTiet = ds, TenDaiDoi = tenDaiDoi };
    }

    public async Task<BanInDanhSachViewModel> BanInAsync(string tab)
    {
        var cay = await _phamVi.CayAsync();
        var list = (await ChoTrinhAsync(tab)).OrderBy(i => i.MaLop).ThenBy(i => i.HocVien.HoTen).ToList();
        var hvIds = list.Select(i => i.HocVien.MaHv).ToList();
        return new BanInDanhSachViewModel
        {
            DonViBenTrai = "HỌC VIỆN KỸ THUẬT QUÂN SỰ",
            TenDonVi = _user.TenDonVi,
            TieuDe = tab == "nn" ? "DANH SÁCH HỌC VIÊN ĐỀ NGHỊ RA NGOÀI DOANH TRẠI THI CHỨNG CHỈ NGOẠI NGỮ" : "DANH SÁCH ĐỀ NGHỊ HỌC VIÊN TRANH THỦ",
            LoaiBan = tab,
            Muc = list,
            TenLop = cay.TatCa.ToDictionary(d => d.MaDv, d => d.TenDv),
            TenDaiDoi = cay.TatCa.Where(d => d.CapDv == CapDonVi.Lop).ToDictionary(d => d.MaDv, d => cay.TenDaiDoi(d.MaDv)),
            KhuVuc = list.GroupBy(i => i.HocVien.MaHv).ToDictionary(g => g.Key, g => g.First().DangKy.KhuVuc),
            NguoiKy = await NguoiKyAsync(),
            NgayIn = _truyVan.Now
        };
    }

    private Task<string> NguoiKyAsync() => XetDuyetService.NguoiKyGanNhatAsync(_db, _user.MaNd);

    /// <summary>
    /// Tiểu đoàn lập công văn thi ngoại ngữ (THINGOAINGU, chihuy_d ký) kèm danh sách học viên (CT_THINGOAINGU), trình Học viện duyệt.
    /// Học viên ra cổng bằng công văn, không dùng vé.
    /// </summary>
    public async Task<KetQua> LapCongVanAsync(LapCongVanViewModel vm)
    {
        if (_user.NhomQuyen != NhomQuyenMa.TieuDoan)
        {
            return KetQua.Fail("Chỉ tài khoản tiểu đoàn lập công văn thi ngoại ngữ.");
        }
        var so = vm.SoCongVan?.Trim() ?? string.Empty;
        if (so.Length == 0 || so.Length > 20)
        {
            return KetQua.Fail("Số công văn bắt buộc, tối đa 20 ký tự.");
        }
        if (string.IsNullOrWhiteSpace(vm.NguoiKy) || string.IsNullOrWhiteSpace(vm.DiaDiem) || vm.TgDi == null || vm.TgVe == null)
        {
            return KetQua.Fail("Phải nhập người ký, địa điểm thi, thời gian đi và thời gian về.");
        }
        var tgDi = ThoiGian.CatGiay(vm.TgDi.Value);
        var tgVe = ThoiGian.CatGiay(vm.TgVe.Value);
        if (tgVe <= tgDi || tgDi.Date != tgVe.Date)
        {
            return KetQua.Fail("Thi ngoại ngữ đi và về trong cùng một ngày, giờ về sau giờ đi.");
        }
        if (tgDi < _truyVan.Now)
        {
            return KetQua.Fail("Thời gian đi đã qua.");
        }
        if (await _db.ThiNgoaiNgus.AnyAsync(c => c.SoCongVan == so))
        {
            return KetQua.Fail($"Số công văn {so} đã có.");
        }
        var lops = await _phamVi.LopCuaToiAsync();
        var maHvs = vm.MaHv.Distinct().ToList();
        var hvs = await _db.HocViens.AsNoTracking().Where(h => maHvs.Contains(h.MaHv) && lops.Contains(h.MaLop)).ToListAsync();
        if (hvs.Count == 0)
        {
            return KetQua.Fail("Chưa chọn học viên nào thuộc tiểu đoàn.");
        }
        var tenNd = await _db.NguoiDungs.Where(n => n.Id == _user.MaNd).Select(n => n.TenNd).FirstOrDefaultAsync() ?? _user.TenDangNhap;
        var cv = new ThiNgoaiNgu
        {
            SoCongVan = so, NgayQd = vm.NgayQd ?? DateOnly.FromDateTime(_truyVan.Now), MaDvDeNghi = _user.MaDonVi, ChiHuyD = vm.NguoiKy.Trim(),
            TrangThaiDuyet = TrangThaiDuyet.ChoHocVien, MaNd = _user.MaNd, TenNd = tenNd
        };
        foreach (var h in hvs)
        {
            cv.ChiTiets.Add(new CtThiNgoaiNgu { SoCongVan = so, MaHv = h.MaHv, TgDi = tgDi, TgVe = tgVe, DiaDiem = vm.DiaDiem.Trim() });
        }
        _db.ThiNgoaiNgus.Add(cv);
        _nhatKy.Ghi("Lập công văn", "THINGOAINGU", so, null,
            new { so_congvan = so, cv.NgayQd, donvi_denghi = cv.MaDvDeNghi, nguoi_ky = cv.ChiHuyD, trangthai_duyet = (int)cv.TrangThaiDuyet, hoc_vien = hvs.Select(h => h.MaHv) });
        await _db.SaveChangesAsync();
        return KetQua.Ok($"Đã lập công văn số {so} cho {hvs.Count} học viên, trình Học viện duyệt.");
    }

    public async Task<BanInDanhSachViewModel?> CongVanAsync(string soCongVan)
    {
        var cv = await _db.ThiNgoaiNgus.AsNoTracking().FirstOrDefaultAsync(c => c.SoCongVan == soCongVan);
        if (cv == null)
        {
            return null;
        }
        var list = (await _truyVan.TrongPhamViAsync(d => d.ThiNgoaiNgu?.SoCongVan == soCongVan)).OrderBy(i => i.MaLop).ThenBy(i => i.HocVien.HoTen).ToList();
        if (list.Count == 0)
        {
            return null;
        }
        var cay = await _phamVi.CayAsync();
        return new BanInDanhSachViewModel
        {
            DonViBenTrai = cay.Ten(cv.MaDvDeNghi).ToUpperInvariant(),
            TenDonVi = cay.Ten(cv.MaDvDeNghi),
            TieuDe = "CÔNG VĂN ĐỀ NGHỊ CHO HỌC VIÊN RA NGOÀI DOANH TRẠI THI CHỨNG CHỈ NGOẠI NGỮ",
            PhuDe = $"Số: {cv.SoCongVan}, ngày {cv.NgayQd:dd/MM/yyyy}",
            LoaiBan = "congvan",
            Muc = list,
            TenLop = cay.TatCa.ToDictionary(d => d.MaDv, d => d.TenDv),
            TenDaiDoi = cay.TatCa.Where(d => d.CapDv == CapDonVi.Lop).ToDictionary(d => d.MaDv, d => cay.TenDaiDoi(d.MaDv)),
            NguoiKy = cv.ChiHuyD ?? string.Empty,
            NgayIn = _truyVan.Now
        };
    }

    public async Task<BanInDanhSachViewModel?> DonNgoaiNguAsync(string maDk)
    {
        var info = await _truyVan.MotAsync(maDk);
        if (info == null || info.DangKy.MaLoai != MaLoaiRaNgoai.NgoaiNgu)
        {
            return null;
        }
        var cay = await _phamVi.CayAsync();
        return new BanInDanhSachViewModel
        {
            DonViBenTrai = "HỌC VIỆN KỸ THUẬT QUÂN SỰ",
            TenDonVi = _user.TenDonVi,
            TieuDe = "ĐƠN ĐỀ NGHỊ RA NGOÀI DOANH TRẠI THI CHỨNG CHỈ NGOẠI NGỮ",
            TenTieuDoan = cay.TenTieuDoan(info.MaLop),
            LoaiBan = "don",
            Muc = [info],
            TenLop = cay.TatCa.ToDictionary(d => d.MaDv, d => d.TenDv),
            TenDaiDoi = new Dictionary<string, string> { [info.MaLop] = cay.TenDaiDoi(info.MaLop) },
            ChucVu = await _db.HocViens.Where(h => h.MaHv == info.HocVien.MaHv).Select(h => new { h.MaHv, Ten = h.ChucVu!.TenChucVu }).ToDictionaryAsync(x => x.MaHv, x => x.Ten),
            NguoiKy = await NguoiKyAsync(),
            NgayIn = _truyVan.Now
        };
    }
}
