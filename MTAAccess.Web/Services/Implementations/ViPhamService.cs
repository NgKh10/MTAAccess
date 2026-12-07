using Microsoft.AspNetCore.Mvc.Rendering;
using MTAAccess.Web.Models.NghiepVu;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Services.Implementations;

public sealed class ViPhamService : IViPhamService
{
    private readonly ApplicationDbContext _db;
    private readonly INguoiDungHienTai _user;
    private readonly IPhamViService _phamVi;
    private readonly IPhanQuyenService _quyen;
    private readonly IDangKyTruyVanService _truyVan;
    private readonly IQuyTacService _quyTac;
    private readonly INhatKyService _nhatKy;

    public ViPhamService(ApplicationDbContext db, INguoiDungHienTai user, IPhamViService phamVi, IPhanQuyenService quyen,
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

    private bool LaVeBinh => _user.NhomQuyen == NhomQuyenMa.VeBinh;

    public async Task<ViPhamIndexViewModel> TrangAsync(string? tab, ViPhamLocViewModel loc)
    {
        var cay = await _phamVi.CayAsync();
        var coSaiLech = !LaVeBinh;
        tab = coSaiLech ? (tab == "vp" ? "vp" : "sl") : "vp";
        var duocGhi = await _quyen.DuocCapNhatAsync(MaMoDun.M11);
        var tenDaiDoi = cay.TatCa.Where(d => d.CapDv == CapDonVi.Lop).ToDictionary(d => d.MaDv, d => cay.TenDaiDoi(d.MaDv));
        if (tab == "sl")
        {
            return new ViPhamIndexViewModel { Tab = tab, CoTabSaiLech = true, Loc = loc, SaiLech = await SaiLechAsync(), DuocGhi = duocGhi, TenDaiDoi = tenDaiDoi };
        }
        loc.TuNgay ??= DateOnly.FromDateTime(_truyVan.Now.AddDays(-60));
        var tu = loc.TuNgay.Value.ToDateTime(TimeOnly.MinValue);
        var lops = await _phamVi.LopCuaToiAsync();
        var q = _db.ViPhams.AsNoTracking().Include(v => v.HocVien)
            .Where(v => v.Tg >= tu && (LaVeBinh || lops.Contains(v.HocVien!.MaLop)));
        if (!string.IsNullOrEmpty(loc.Loi))
        {
            q = q.Where(v => v.TenViPham == loc.Loi);
        }
        if (byte.TryParse(loc.MucDo, out var md) && Enum.IsDefined(typeof(MucDoViPham), md))
        {
            var mucDo = (MucDoViPham)md;
            q = q.Where(v => v.MucDo == mucDo);
        }
        var list = await q.OrderByDescending(v => v.Tg).ToListAsync();
        return new ViPhamIndexViewModel
        {
            Tab = "vp",
            CoTabSaiLech = coSaiLech,
            Loc = loc,
            Trang = TrangDuLieu<ViPham>.Tao(list, loc.Trang, 25),
            CacLoi = (await _db.ViPhams.AsNoTracking().Select(v => v.TenViPham).Distinct().ToListAsync())
                .Union(GoiYViPham.TatCa.Select(g => g.Ten)).Distinct().OrderBy(t => t).Select(t => new SelectListItem(t, t, t == loc.Loi)).ToList(),
            DuocGhi = duocGhi,
            TenDaiDoi = tenDaiDoi
        };
    }

    public async Task<ViPhamFormViewModel> FormAsync(string? maHv, string? tenViPham)
    {
        var vm = new ViPhamFormViewModel { MaHv = maHv, TenViPham = tenViPham, Tg = _truyVan.Now };
        if (tenViPham != null)
        {
            vm.MucDo = GoiYViPham.MucDoCua(tenViPham);
        }
        await NapLuaChonAsync(vm);
        return vm;
    }

    public async Task NapLuaChonAsync(ViPhamFormViewModel vm)
    {
        var lops = await _phamVi.LopCuaToiAsync();
        var hvs = await _db.HocViens.AsNoTracking().Include(h => h.Lop).Where(h => LaVeBinh || lops.Contains(h.MaLop)).OrderBy(h => h.MaHv).ToListAsync();
        vm.GoiYHocVien = hvs.Select(h => (h.MaHv, $"{h.HoTen} - {h.Lop!.TenDv}")).ToList();
    }

    public async Task<KetQua> GhiAsync(ViPhamFormViewModel vm)
    {
        if (_user.NhomQuyen is not (NhomQuyenMa.VeBinh or NhomQuyenMa.DaiDoi or NhomQuyenMa.TieuDoan or NhomQuyenMa.HocVien))
        {
            return KetQua.Fail("Chỉ vệ binh và các cấp chỉ huy ghi được vi phạm.");
        }
        var hv = await _db.HocViens.AsNoTracking().FirstOrDefaultAsync(h => h.MaHv == vm.MaHv);
        if (hv == null || (!LaVeBinh && !(await _phamVi.LopCuaToiAsync()).Contains(hv.MaLop)))
        {
            return KetQua.Fail("Mã học viên không đúng hoặc ngoài phạm vi quản lý.");
        }
        if (!Enum.IsDefined(vm.MucDo))
        {
            return KetQua.Fail("Mức độ vi phạm không hợp lệ.");
        }
        var tg = ThoiGian.CatGiay(vm.Tg!.Value);
        if (tg > _truyVan.Now)
        {
            return KetQua.Fail("Thời gian vi phạm không được sau thời điểm hiện tại.");
        }
        // Vi phạm gắn với lượt ra vào gần nhất của học viên trong ngày (nếu có).
        var dau = tg.Date;
        var maLuot = await _db.LuotRaVaos.Where(l => l.MaHv == hv.MaHv && l.TgGhi >= dau && l.TgGhi <= tg)
            .OrderByDescending(l => l.TgGhi).Select(l => (int?)l.MaLuot).FirstOrDefaultAsync();
        var v = new ViPham
        {
            MaHv = hv.MaHv, MaLuot = maLuot, TenViPham = vm.TenViPham!.Trim(), MucDo = vm.MucDo, Tg = tg, MaNd = _user.MaNd,
            TenNd = await _db.NguoiDungs.Where(n => n.Id == _user.MaNd).Select(n => n.TenNd).FirstOrDefaultAsync() ?? _user.TenDangNhap
        };
        _db.ViPhams.Add(v);
        await _db.SaveChangesAsync();
        await _nhatKy.GhiNgayAsync("Thêm", "VIPHAM", v.MaVp, null, new { v.MaHv, ma_luotravao = v.MaLuot, ten_vipham = v.TenViPham, mucdo = (int)v.MucDo, ngay_ghinhan = v.Tg });
        return KetQua.Ok($"Đã ghi vi phạm của {hv.HoTen}.");
    }

    /// <summary>Đối chiếu kế hoạch được duyệt với thực tế tại cổng trong <paramref name="soNgay"/> ngày.</summary>
    public async Task<IReadOnlyList<DongSaiLech>> SaiLechAsync(int soNgay = 14)
    {
        var now = _truyVan.Now;
        var tu = now.AddDays(-soNgay);
        var kq = new List<DongSaiLech>();
        foreach (var i in await _truyVan.TrongPhamViAsync(d => d.TgDi >= tu))
        {
            var dk = i.DangKy;
            if (i.TrangThai == TrangThaiDangKy.QuaGio)
            {
                kq.Add(new DongSaiLech(i, "Quá giờ chưa có mặt ở đại đội", "st-err", i.Ra != null ? "Ra " + ThoiGian.NgayGio(i.Ra.TgGhi) : "Chưa ra cổng", ThoiGian.ThoiLuong(i.PhutQuaGio)));
            }
            else if (i.PhutMuon > 0)
            {
                kq.Add(new DongSaiLech(i, "Có mặt muộn", "st-err", $"{ThoiGian.NgayGio(i.Ra?.TgGhi)} - {ThoiGian.NgayGio(dk.TgCoMat)}", ThoiGian.ThoiLuong(i.PhutMuon)));
            }
            else if (i.TrangThai == TrangThaiDangKy.KhongRa)
            {
                kq.Add(new DongSaiLech(i, "Đã phát vé nhưng không ra cổng", "st-wait", "Không có lượt ra", string.Empty));
            }
            else if (i.TrangThai == TrangThaiDangKy.DaVaoChuaCoMat && ThoiGian.SoPhut(i.Vao!.TgGhi, now) > 60)
            {
                kq.Add(new DongSaiLech(i, "Đã vào cổng, đại đội chưa xác nhận có mặt", "st-wait", "Vào " + ThoiGian.NgayGio(i.Vao.TgGhi), ThoiGian.ThoiLuong(ThoiGian.SoPhut(i.Vao.TgGhi, now))));
            }
            else if (i.Ra != null && ThoiGian.SoPhut(dk.TgDi, i.Ra.TgGhi) > 120)
            {
                kq.Add(new DongSaiLech(i, "Ra cổng muộn hơn kế hoạch", "st-wait", "Ra " + ThoiGian.NgayGio(i.Ra.TgGhi), ThoiGian.ThoiLuong(ThoiGian.SoPhut(dk.TgDi, i.Ra.TgGhi))));
            }
        }
        return kq.OrderBy(x => x.Css == "st-err" ? 0 : 1).ThenByDescending(x => x.Info.DangKy.TgDi).ToList();
    }
}
