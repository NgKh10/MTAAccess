using MTAAccess.Web.Models.NghiepVu;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Services.Implementations;

/// <summary>
/// M09. Cổng chỉ soát giấy tờ và ghi vi phạm: vé đang cấp (kèm giấy tranh thủ nếu có) hoặc công văn thi ngoại ngữ,
/// đơn đã duyệt đủ cấp, đúng ngày đi. Cổng không kiểm soát giờ vào; giờ có mặt do đại đội xác nhận ở M08.
/// </summary>
public sealed class RaVaoService : IRaVaoService
{
    private readonly ApplicationDbContext _db;
    private readonly INguoiDungHienTai _user;
    private readonly IPhamViService _phamVi;
    private readonly IPhanQuyenService _quyen;
    private readonly IDangKyTruyVanService _truyVan;
    private readonly INhatKyService _nhatKy;

    public RaVaoService(ApplicationDbContext db, INguoiDungHienTai user, IPhamViService phamVi, IPhanQuyenService quyen,
        IDangKyTruyVanService truyVan, INhatKyService nhatKy)
    {
        _db = db;
        _user = user;
        _phamVi = phamVi;
        _quyen = quyen;
        _truyVan = truyVan;
        _nhatKy = nhatKy;
    }

    /// <summary>Đơn còn hiệu lực ở cổng: đã duyệt đủ cấp, có giấy tờ (vé chưa thu hoặc công văn), chưa ghi lượt vào.</summary>
    private static bool ConHieuLuc(DangKyInfo i) =>
        i.DaDuocDuyet && i.Vao == null && i.DangKy.TgCoMat == null &&
        (i.DungVe ? i.CapGiay != null && i.CapGiay.TgThu == null : i.SoCongVan != null);

    public async Task<CongIndexViewModel> TrangAsync(string? ma)
    {
        var now = _truyVan.Now;
        var homNay = now.Date;
        var tu = homNay.AddDays(-7);
        var cay = await _phamVi.CayAsync();
        // Cổng Học viện kiểm soát mọi học viên nên không giới hạn theo đơn vị.
        var dangHieuLuc = (await _truyVan.TatCaAsync(d => d.TgCoMat == null && d.TgVe >= tu && d.TrangThaiDuyet == TrangThaiDuyet.DaDuyet)).Where(ConHieuLuc).ToList();
        var ngayMai = homNay.AddDays(1);
        var luot = await _db.LuotRaVaos.AsNoTracking().Include(l => l.HocVien).Include(l => l.CapPhat)
            .Where(l => l.TgGhi >= homNay && l.TgGhi < ngayMai && l.Huong != HuongRaVao.CoMat)
            .OrderByDescending(l => l.TgGhi).ToListAsync();
        return new CongIndexViewModel
        {
            Ngay = now,
            Ma = ma,
            KetQuaKiemTra = string.IsNullOrWhiteSpace(ma) ? null : await KiemTraAsync(ma),
            DuocGhi = await _quyen.DuocCapNhatAsync(MaMoDun.M09),
            ChoRa = dangHieuLuc.Where(i => i.Ra == null && i.DangKy.TgDi.Date <= homNay).OrderBy(i => i.DangKy.TgDi).ToList(),
            DangONgoai = dangHieuLuc.Where(i => i.Ra != null).OrderBy(i => i.DangKy.TgVe).ToList(),
            LuotTrongNgay = luot.Select(l => new DongLuotTrongNgay(l.TgGhi, l.Huong, l.HocVien!.HoTen,
                l.CapPhat?.SoGiay ?? (l.SoCongVan != null ? "CV " + l.SoCongVan : ""), l.NguoiGhi)).ToList(),
            TenLop = cay.TatCa.ToDictionary(d => d.MaDv, d => d.TenDv),
            TenDaiDoi = cay.TatCa.Where(d => d.CapDv == CapDonVi.Lop).ToDictionary(d => d.MaDv, d => cay.TenDaiDoi(d.MaDv))
        };
    }

    /// <summary>Tra số vé, số giấy nghỉ phép hoặc mã học viên (thi ngoại ngữ đi bằng công văn thì tra mã học viên).</summary>
    public async Task<KetQuaKiemTraCong?> KiemTraAsync(string? ma)
    {
        ma = ma?.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(ma) || ma.Length > 20)
        {
            return null;
        }
        var ung = await _truyVan.TatCaAsync(d => d.TgCoMat == null && (d.MaHv == ma
            || (d.TranhThu != null && d.TranhThu.SoGiayNp == ma)
            || d.CapGiays.Any(c => c.TgThu == null && c.SoGiay == ma)));
        var info = ung.Where(ConHieuLuc).OrderBy(i => i.DangKy.TgDi).FirstOrDefault();
        var laHocVien = await _db.HocViens.AnyAsync(h => h.MaHv == ma);
        if (info == null)
        {
            var g = await _db.GiayRaVaos.AsNoTracking().FirstOrDefaultAsync(x => x.SoGiay == ma);
            var lyDo = g == null && !laHocVien && ung.Count == 0 ? "Không tìm thấy số vé, số giấy nghỉ phép hoặc mã học viên."
                : g?.TrangThai == TrangThaiGiay.Mat ? "Vé này đã được báo mất."
                : "Không có đơn đã duyệt còn hiệu lực (chưa phát vé, chưa có công văn hoặc đã vào).";
            return new KetQuaKiemTraCong { HopLe = false, LyDoKhongHopLe = lyDo, MaHvGhiViPham = laHocVien ? ma : ung.FirstOrDefault()?.HocVien.MaHv };
        }
        var now = _truyVan.Now;
        var huong = info.Ra == null ? HuongRaVao.Ra : HuongRaVao.Vao;
        string? canhBao = null;
        var chan = false;
        if (huong == HuongRaVao.Ra && (now.Date < info.DangKy.TgDi.Date || now.Date > info.DangKy.TgVe.Date))
        {
            canhBao = $"Không đúng ngày được ra ngoài ({ThoiGian.NgayGio(info.DangKy.TgDi)} đến {ThoiGian.NgayGio(info.DangKy.TgVe)}).";
            chan = true;
        }
        var cay = await _phamVi.CayAsync();
        return new KetQuaKiemTraCong
        {
            HopLe = true, Info = info, Huong = huong, CanhBao = canhBao, CanhBaoNghiemTrong = chan, BiChan = chan,
            TenLop = cay.Ten(info.MaLop), TenDaiDoi = cay.TenDaiDoi(info.MaLop)
        };
    }

    public async Task<KetQua> GhiLuotAsync(GhiLuotViewModel vm)
    {
        if (_user.NhomQuyen != NhomQuyenMa.VeBinh)
        {
            return KetQua.Fail("Chỉ tài khoản vệ binh ghi được lượt ra vào.");
        }
        var info = await _truyVan.MotAsync(vm.MaDk, kiemTraPhamVi: false);
        if (info == null || !ConHieuLuc(info))
        {
            return KetQua.Fail("Đơn không còn hiệu lực ở cổng.");
        }
        var huong = info.Ra == null ? HuongRaVao.Ra : HuongRaVao.Vao;
        if (huong != vm.Huong)
        {
            return KetQua.Fail("Hướng ra vào không khớp với trạng thái hiện tại. Hãy kiểm tra lại giấy tờ.");
        }
        var now = _truyVan.Now;
        var hv = info.HocVien;
        if (huong == HuongRaVao.Ra && (now.Date < info.DangKy.TgDi.Date || now.Date > info.DangKy.TgVe.Date))
        {
            return KetQua.Fail("Không đúng ngày được ra ngoài.");
        }
        var tenNd = await _db.NguoiDungs.Where(n => n.Id == _user.MaNd).Select(n => n.TenNd).FirstOrDefaultAsync() ?? _user.TenDangNhap;
        if (huong == HuongRaVao.Ra && !vm.DatYeuCau)
        {
            var vp = new ViPham
            {
                MaHv = hv.MaHv, TenViPham = TenViPham.LeTiet, MucDo = GoiYViPham.MucDoCua(TenViPham.LeTiet), Tg = now, MaNd = _user.MaNd, TenNd = tenNd
            };
            _db.ViPhams.Add(vp);
            _nhatKy.Ghi("Thêm", "VIPHAM", hv.MaHv, null, new { vp.MaHv, ten_vipham = vp.TenViPham }, "Không đạt kiểm tra khi ra cổng");
            await _db.SaveChangesAsync();
            return new KetQua { ThanhCong = true, ThongBao = $"Đã ghi vi phạm. {hv.HoTen} chưa được ra cổng.", CanhBao = ["Học viên không đạt yêu cầu kiểm tra."] };
        }
        var l = new LuotRaVao
        {
            MaLanCap = info.CapGiay?.MaLanCap, SoCongVan = info.CapGiay == null ? info.SoCongVan : null, MaHv = hv.MaHv,
            Huong = huong, TgGhi = now, NguoiGhi = tenNd
        };
        _db.LuotRaVaos.Add(l);
        if (info.CapGiay != null)
        {
            // Tích kê: vệ binh giữ khi học viên ra, trả lại khi vào.
            var g = await _db.GiayRaVaos.FirstAsync(x => x.SoGiay == info.CapGiay.SoGiay);
            g.TrangThaiTichKe = huong == HuongRaVao.Ra ? TrangThaiTichKe.DangGiuOCong : TrangThaiTichKe.Con;
        }
        _nhatKy.Ghi(huong == HuongRaVao.Ra ? "Ghi lượt ra" : "Ghi lượt vào", "LUOTRAVAO", hv.MaHv, null,
            new { ma_lancap = l.MaLanCap, so_congvan = l.SoCongVan, huongdi = (int)l.Huong, thoigian_ghi = l.TgGhi, nguoi_ghi = l.NguoiGhi });
        var canhBao = new List<string>();
        if (huong == HuongRaVao.Vao && !vm.DatYeuCau)
        {
            _db.ViPhams.Add(new ViPham
            {
                MaHv = hv.MaHv, LuotRaVao = l, TenViPham = TenViPham.LeTiet, MucDo = GoiYViPham.MucDoCua(TenViPham.LeTiet), Tg = now, MaNd = _user.MaNd, TenNd = tenNd
            });
            _nhatKy.Ghi("Thêm", "VIPHAM", hv.MaHv, null, new { ten_vipham = TenViPham.LeTiet }, "Không đạt kiểm tra khi vào cổng");
            canhBao.Add("Đã ghi vi phạm lễ tiết, tác phong.");
        }
        await _db.SaveChangesAsync();
        var them = huong == HuongRaVao.Vao ? " Học viên về đại đội để xác nhận có mặt." : string.Empty;
        return new KetQua { ThanhCong = true, ThongBao = $"{hv.HoTen}: đã ghi {(huong == HuongRaVao.Ra ? "ra" : "vào")} cổng lúc {now:HH:mm}.{them}", CanhBao = canhBao };
    }
}
