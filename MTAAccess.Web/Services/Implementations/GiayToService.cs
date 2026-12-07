using Microsoft.AspNetCore.Mvc.Rendering;
using MTAAccess.Web.Models.NghiepVu;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Services.Implementations;

/// <summary>
/// M08. Vé ra vào của đại đội (GIAYRAVAO) dùng lại nhiều lần: phát vé cho đơn đã duyệt (CAPPHATGIAY), xác nhận học viên
/// có mặt ở đại đội (LUOTRAVAO huongdi = 3, so_phutmuon) rồi thu vé về tủ (CAPPHATGIAY.thoigian_thu), tự ghi vi phạm về muộn.
/// Tranh thủ dùng chung vé, học viên mang kèm giấy nghỉ phép có số riêng (TRANHTHU.so_giaynp).
/// </summary>
public sealed class GiayToService : IGiayToService
{
    private readonly ApplicationDbContext _db;
    private readonly INguoiDungHienTai _user;
    private readonly IPhamViService _phamVi;
    private readonly IPhanQuyenService _quyen;
    private readonly IDangKyTruyVanService _truyVan;
    private readonly IQuyTacService _quyTac;
    private readonly INhatKyService _nhatKy;

    public GiayToService(ApplicationDbContext db, INguoiDungHienTai user, IPhamViService phamVi, IPhanQuyenService quyen,
        IDangKyTruyVanService truyVan, IQuyTacService quyTac, INhatKyService nhatKy)
    {
        _db = db;
        _user = user;
        _phamVi = phamVi;
        _quyen = quyen;
        _truyVan = truyVan;
        _quyTac = quyTac;
        _nhatKy = nhatKy;
    }

    private static readonly TrangThaiDangKy[] ChoCoMat =
        [TrangThaiDangKy.DaCapGiay, TrangThaiDangKy.DangONgoai, TrangThaiDangKy.QuaGio, TrangThaiDangKy.DaVaoChuaCoMat, TrangThaiDangKy.KhongRa];

    public async Task<CapGiayIndexViewModel> TrangAsync(string tab)
    {
        var cay = await _phamVi.CayAsync();
        var duoc = await _quyen.DuocCapNhatAsync(MaMoDun.M08);
        var all = await _truyVan.TrongPhamViAsync(d => d.TgCoMat == null);
        if (tab == "comat")
        {
            // Đơn đã phát vé (hoặc thi ngoại ngữ đã duyệt) mà đại đội chưa xác nhận có mặt; lần cấp đã thu thì thôi.
            var dang = all.Where(i => ChoCoMat.Contains(i.TrangThai) && (i.DungVe ? i.CapGiay?.TgThu == null : i.Ra != null))
                .OrderBy(i => i.DangKy.TgVe).ToList();
            return new CapGiayIndexViewModel { Tab = tab, TenDonVi = _user.TenDonVi, DuocCapNhat = duoc, DangCap = dang };
        }
        var cho = all.Where(i => i.TrangThai == TrangThaiDangKy.DaDuyet).OrderBy(i => i.DangKy.TgDi).ToList();
        var ddIds = cho.Select(i => cay.DaiDoiCua(i.MaLop)?.MaDv).Distinct().ToList();
        var tu = await _db.GiayRaVaos.AsNoTracking()
            .Where(g => g.TrangThai == TrangThaiGiay.TrongKho && ddIds.Contains(g.MaDv))
            .OrderBy(g => g.SoGiay).ToListAsync();
        var dong = cho.Select(i =>
        {
            var dd = cay.DaiDoiCua(i.MaLop)?.MaDv;
            return new DongChoCapGiay(i, tu.Where(g => g.MaDv == dd).ToList());
        }).ToList();
        return new CapGiayIndexViewModel { Tab = "cap", TenDonVi = _user.TenDonVi, DuocCapNhat = duoc, ChoCap = dong };
    }

    private async Task<string> TenNguoiDungAsync() =>
        await _db.NguoiDungs.Where(n => n.Id == _user.MaNd).Select(n => n.TenNd).FirstOrDefaultAsync() ?? _user.TenDangNhap;

    public async Task<KetQua> CapVeAsync(string maDk, string? soGiay)
    {
        var info = await _truyVan.MotAsync(maDk);
        if (info == null || info.TrangThai != TrangThaiDangKy.DaDuyet || !info.DungVe)
        {
            return KetQua.Fail("Đơn không ở trạng thái chờ phát vé.");
        }
        var cay = await _phamVi.CayAsync();
        var dd = cay.DaiDoiCua(info.MaLop)!.MaDv;
        var g = await _db.GiayRaVaos.FirstOrDefaultAsync(x => x.SoGiay == soGiay && x.MaDv == dd);
        if (g == null || g.TrangThai != TrangThaiGiay.TrongKho)
        {
            return KetQua.Fail("Vé đã chọn không còn trong tủ của đại đội.");
        }
        var now = _truyVan.Now;
        g.TrangThai = TrangThaiGiay.DangCap;
        var cg = new CapPhatGiay
        {
            SoGiay = g.SoGiay, MaRaNgoai = info.DangKy.RaNgoai?.MaRaNgoai, SoGiayNp = info.DangKy.TranhThu?.SoGiayNp,
            NguoiCap = await TenNguoiDungAsync(), TgCap = now
        };
        _db.CapPhatGiays.Add(cg);
        await _db.SaveChangesAsync();
        await _nhatKy.GhiNgayAsync("Phát vé", "CAPPHATGIAY", cg.MaLanCap, null,
            new { cg.SoGiay, ma_rangoai = cg.MaRaNgoai, so_giaynp = cg.SoGiayNp, nguoicap = cg.NguoiCap, thoigian_cap = cg.TgCap });
        return KetQua.Ok($"Đã phát vé số {g.SoGiay} cho {info.HocVien.HoTen}" + (cg.SoGiayNp != null ? $", kèm giấy nghỉ phép số {cg.SoGiayNp}." : "."));
    }

    /// <summary>
    /// Đại đội xác nhận học viên đã có mặt: ghi lượt có mặt (LUOTRAVAO huongdi = 3, so_phutmuon), thu vé về tủ.
    /// Có mặt muộn hơn giờ phải có mặt (đã lấy theo giờ của đại đội) thì tự ghi vi phạm về muộn gắn với lượt đó.
    /// </summary>
    public async Task<KetQua> XacNhanCoMatAsync(string maDk)
    {
        var info = await _truyVan.MotAsync(maDk);
        if (info == null || !ChoCoMat.Contains(info.TrangThai) || info.TrangThai == TrangThaiDangKy.DaCapGiay || info.TrangThai == TrangThaiDangKy.KhongRa)
        {
            return KetQua.Fail("Đơn không ở trạng thái chờ xác nhận có mặt (học viên chưa ra ngoài).");
        }
        var now = _truyVan.Now;
        var dk = info.DangKy;
        var phut = now > dk.TgVe ? ThoiGian.SoPhut(dk.TgVe, now) : 0;
        var tenNd = await TenNguoiDungAsync();
        var l = new LuotRaVao
        {
            MaLanCap = info.CapGiay?.MaLanCap, SoCongVan = info.CapGiay == null ? dk.ThiNgoaiNgu?.SoCongVan : null, MaHv = dk.MaHv,
            Huong = HuongRaVao.CoMat, TgGhi = now, NguoiGhi = tenNd, SoPhutMuon = phut
        };
        _db.LuotRaVaos.Add(l);
        string? soVe = null;
        if (info.CapGiay != null)
        {
            var cg = await _db.CapPhatGiays.Include(c => c.GiayRaVao).FirstAsync(c => c.MaLanCap == info.CapGiay.MaLanCap);
            cg.TgThu = now;
            if (cg.GiayRaVao!.TrangThai == TrangThaiGiay.DangCap)
            {
                cg.GiayRaVao.TrangThai = TrangThaiGiay.TrongKho;
            }
            cg.GiayRaVao.TrangThaiTichKe = TrangThaiTichKe.Con;
            soVe = cg.SoGiay;
        }
        var thongBao = $"Đã xác nhận {info.HocVien.HoTen} có mặt" + (soVe != null ? $", thu vé số {soVe} về tủ." : ".");
        if (phut > 0)
        {
            var v = new ViPham
            {
                MaHv = info.HocVien.MaHv, LuotRaVao = l, TenViPham = TenViPham.VeMuon, MucDo = GoiYViPham.MucDoCua(TenViPham.VeMuon),
                Tg = now, MaNd = _user.MaNd, TenNd = tenNd
            };
            _db.ViPhams.Add(v);
            _nhatKy.Ghi("Thêm", "VIPHAM", info.HocVien.MaHv, null,
                new { v.MaHv, ten_vipham = v.TenViPham, mucdo = (int)v.MucDo, so_phutmuon = phut }, "Tự động khi xác nhận có mặt muộn");
            thongBao += $" Đã ghi vi phạm về muộn {ThoiGian.ThoiLuong(phut)}.";
        }
        _nhatKy.Ghi("Xác nhận có mặt", "LUOTRAVAO", dk.MaHv, null, new { huongdi = 3, thoigian_ghi = now, so_phutmuon = phut, so_giay = soVe });
        await _db.SaveChangesAsync();
        return KetQua.Ok(thongBao);
    }

    /// <summary>Thu vé khi học viên chưa ra cổng (hủy lần ra ngoài này).</summary>
    public async Task<KetQua> ThuHoiAsync(int maCap, bool xacNhanChuaRa)
    {
        var cg = await _db.CapPhatGiays.Include(c => c.GiayRaVao).FirstOrDefaultAsync(c => c.MaLanCap == maCap);
        var maDk = cg == null ? null : cg.MaRaNgoai != null ? DangKy.KhoaRaNgoai(cg.MaRaNgoai.Value) : DangKy.KhoaTranhThu(cg.SoGiayNp!);
        var info = maDk == null ? null : await _truyVan.MotAsync(maDk);
        if (cg == null || info == null || cg.TgThu != null)
        {
            return KetQua.Fail("Không tìm thấy vé đang cấp trong phạm vi quản lý.");
        }
        if (info.Ra != null)
        {
            return KetQua.Fail("Học viên đã ra cổng. Khi học viên về, dùng Xác nhận có mặt để thu vé.");
        }
        if (!xacNhanChuaRa)
        {
            return KetQua.XacNhan(["Học viên chưa ra cổng. Thu vé đồng nghĩa hủy lần ra ngoài này."]);
        }
        cg.TgThu = _truyVan.Now;
        if (cg.GiayRaVao!.TrangThai == TrangThaiGiay.DangCap)
        {
            cg.GiayRaVao.TrangThai = TrangThaiGiay.TrongKho;
        }
        _nhatKy.Ghi("Thu vé", "CAPPHATGIAY", maCap, null, new { thoigian_thu = cg.TgThu, cg.SoGiay }, "Học viên không ra ngoài");
        await _db.SaveChangesAsync();
        return KetQua.Ok($"Đã thu vé số {cg.SoGiay} về tủ.");
    }

    private async Task<GiayRaVao?> VeTrongPhamViAsync(string soGiay)
    {
        var g = await _db.GiayRaVaos.FirstOrDefaultAsync(x => x.SoGiay == soGiay);
        return g != null && await _phamVi.TrongPhamViAsync(g.MaDv) ? g : null;
    }

    public async Task<BaoMatGiayViewModel?> FormBaoMatAsync(string soGiay)
    {
        var g = await VeTrongPhamViAsync(soGiay);
        return g == null || g.TrangThai is TrangThaiGiay.Mat or TrangThaiGiay.Huy ? null : new BaoMatGiayViewModel { SoGiay = g.SoGiay };
    }

    public async Task<KetQua> BaoMatAsync(BaoMatGiayViewModel vm)
    {
        var g = await VeTrongPhamViAsync(vm.SoGiay);
        if (g == null || g.TrangThai is TrangThaiGiay.Mat or TrangThaiGiay.Huy)
        {
            return KetQua.Fail("Không tìm thấy vé.");
        }
        var cu = g.TrangThai;
        var cg = await _db.CapPhatGiays.FirstOrDefaultAsync(c => c.SoGiay == g.SoGiay && c.TgThu == null);
        if (cg != null)
        {
            cg.TgThu = _truyVan.Now;
        }
        g.TrangThai = TrangThaiGiay.Mat;
        g.TrangThaiTichKe = TrangThaiTichKe.Mat;
        _nhatKy.Ghi("Báo mất vé", "GIAYRAVAO", g.SoGiay, new { trangthai_giay = (int)cu }, new { trangthai_giay = (int)TrangThaiGiay.Mat }, vm.NoiDung);
        await _db.SaveChangesAsync();
        return KetQua.Ok($"Đã ghi nhận mất vé số {g.SoGiay}.");
    }

    public async Task<KetQua> TimThayAsync(string soGiay)
    {
        var g = await VeTrongPhamViAsync(soGiay);
        if (g == null || g.TrangThai != TrangThaiGiay.Mat)
        {
            return KetQua.Fail("Vé không ở trạng thái mất.");
        }
        g.TrangThai = TrangThaiGiay.TrongKho;
        g.TrangThaiTichKe = TrangThaiTichKe.Con;
        _nhatKy.Ghi("Sửa", "GIAYRAVAO", g.SoGiay, new { trangthai_giay = (int)TrangThaiGiay.Mat }, new { trangthai_giay = (int)g.TrangThai }, "Tìm thấy vé báo mất");
        await _db.SaveChangesAsync();
        return KetQua.Ok($"Đã đưa vé số {g.SoGiay} về tủ.");
    }

    public async Task<KhoGiayViewModel> KhoAsync(string? maDv)
    {
        var cay = await _phamVi.CayAsync();
        var dds = cay.CacDaiDoi().Where(d => cay.ThuocVe(d.MaDv, _user.MaDonVi)).ToList();
        var dd = dds.FirstOrDefault(d => d.MaDv == maDv) ?? dds.FirstOrDefault();
        if (dd == null)
        {
            return new KhoGiayViewModel { TenDonVi = _user.TenDonVi };
        }
        var gs = await _db.GiayRaVaos.AsNoTracking().Where(g => g.MaDv == dd.MaDv).OrderBy(g => g.SoGiay).ToListAsync();
        var so = gs.Select(g => g.SoGiay).ToList();
        var caps = await _db.CapPhatGiays.AsNoTracking()
            .Include(c => c.RaNgoai).ThenInclude(r => r!.HocVien)
            .Include(c => c.TranhThu).ThenInclude(t => t!.HocVien)
            .Where(c => so.Contains(c.SoGiay)).ToListAsync();
        var dong = gs.Select(g =>
        {
            var cs = caps.Where(c => c.SoGiay == g.SoGiay).OrderByDescending(c => c.TgCap).ToList();
            var cuoi = cs.FirstOrDefault();
            return new DongKhoGiay(g, cs.Count, cuoi?.TgCap, cuoi?.RaNgoai?.HocVien ?? cuoi?.TranhThu?.HocVien);
        }).ToList();
        return new KhoGiayViewModel
        {
            TenDonVi = _user.TenDonVi,
            MaDv = dd.MaDv,
            CacDaiDoi = dds.Select(d => new SelectListItem(d.TenDv, d.MaDv, d.MaDv == dd.MaDv)).ToList(),
            Giay = dong,
            DinhMuc = await _quyTac.DinhMucVeAsync(dd.MaDv),
            DuocCapNhat = await _quyen.DuocCapNhatAsync(MaMoDun.M08)
        };
    }

    /// <summary>
    /// Cấp bổ sung vé cho đủ định mức FLOOR(quân số × tỷ lệ). Vé đang có (không mất, không hủy) được giữ lại,
    /// chỉ in thêm phần còn thiếu; vé và tích kê in cùng số {đại đội}-{thứ tự}.
    /// </summary>
    public async Task<KetQua> BoSungVeAsync(string maDv)
    {
        var cay = await _phamVi.CayAsync();
        var dd = cay.Tim(maDv);
        if (dd == null || dd.CapDv != CapDonVi.DaiDoi || !cay.ThuocVe(maDv, _user.MaDonVi))
        {
            return KetQua.Fail("Đơn vị không hợp lệ.");
        }
        var dm = await _quyTac.DinhMucVeAsync(maDv);
        if (dm.ConThieu == 0)
        {
            return KetQua.Fail($"{dd.TenDv} đã đủ định mức {dm.DinhMuc} vé.");
        }
        var tienTo = maDv[1..] + "-";
        var daCo = await _db.GiayRaVaos.Where(g => g.SoGiay.StartsWith(tienTo)).Select(g => g.SoGiay).ToListAsync();
        var cuoi = daCo.Select(s => int.TryParse(s.Split('-').Last(), out var n) ? n : 0).DefaultIfEmpty(0).Max();
        for (var i = 1; i <= dm.ConThieu; i++)
        {
            _db.GiayRaVaos.Add(new GiayRaVao { SoGiay = tienTo + (cuoi + i).ToString("000"), MaDv = maDv, TrangThai = TrangThaiGiay.TrongKho });
        }
        _nhatKy.Ghi("Bổ sung vé", "GIAYRAVAO", $"{tienTo}{cuoi + 1:000}", null, new { ma_donvi = maDv, so_luong = dm.ConThieu, dinh_muc = dm.DinhMuc });
        await _db.SaveChangesAsync();
        return KetQua.Ok($"Đã cấp bổ sung {dm.ConThieu} vé cho {dd.TenDv}, đủ định mức {dm.DinhMuc} vé.");
    }

    public async Task<GiayNghiPhepViewModel?> GiayTranhThuAsync(string maDk)
    {
        var info = await _truyVan.MotAsync(maDk);
        if (info == null || info.SoGiayTranhThu == null || !info.DaDuocDuyet)
        {
            return null;
        }
        var cay = await _phamVi.CayAsync();
        return new GiayNghiPhepViewModel
        {
            Info = info,
            SoGiay = info.SoGiayTranhThu,
            TenLop = cay.Ten(info.MaLop),
            TenDaiDoi = cay.TenDaiDoi(info.MaLop),
            TenTieuDoan = cay.TenTieuDoan(info.MaLop),
            TenChucVu = await _db.ChucVus.Where(c => c.MaChucVu == info.HocVien.MaChucVu).Select(c => c.TenChucVu).FirstOrDefaultAsync() ?? string.Empty,
            NgayIn = _truyVan.Now
        };
    }
}
