using Microsoft.AspNetCore.Mvc.Rendering;
using MTAAccess.Web.Models.NghiepVu;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Services.Implementations;

/// <summary>
/// M04. Lớp lập đơn: ra ngoài ghi vào RANGOAI, tranh thủ ghi vào TRANHTHU (so_giaynp cấp ngay khi lập).
/// Đơn mới ở trạng thái nháp (trangthai_duyet = 0); lớp gửi một lần tất cả đơn nháp lên đại đội.
/// Thi ngoại ngữ do tiểu đoàn lập công văn ở M06, không lập ở đây.
/// </summary>
public sealed class DangKyService : IDangKyService
{
    private static readonly (string Ma, string Ten)[] LoaiTrenForm =
    [
        (MaLoaiRaNgoai.NgayNghi, "Ra ngoài ngày nghỉ, cuối tuần"),
        (MaLoaiRaNgoai.GioNghi, "Ra ngoài giờ nghỉ ngày hành chính"),
        ("TT", "Tranh thủ về địa phương")
    ];

    private readonly ApplicationDbContext _db;
    private readonly INguoiDungHienTai _user;
    private readonly IPhamViService _phamVi;
    private readonly IPhanQuyenService _quyen;
    private readonly IDangKyTruyVanService _truyVan;
    private readonly IQuyTacService _quyTac;
    private readonly INhatKyService _nhatKy;
    private readonly ITinhThanhService _tinh;

    public DangKyService(ApplicationDbContext db, INguoiDungHienTai user, IPhamViService phamVi, IPhanQuyenService quyen,
        IDangKyTruyVanService truyVan, IQuyTacService quyTac, INhatKyService nhatKy, ITinhThanhService tinh)
    {
        _db = db;
        _user = user;
        _phamVi = phamVi;
        _quyen = quyen;
        _truyVan = truyVan;
        _quyTac = quyTac;
        _nhatKy = nhatKy;
        _tinh = tinh;
    }

    public async Task<DanhSachDeNghiIndexViewModel?> TrangDanhSachAsync(string? maLop, string? tab)
    {
        var cay = await _phamVi.CayAsync();
        var lops = await _phamVi.LopCuaToiAsync();
        if (lops.Count == 0)
        {
            return null;
        }
        var lop = _user.LaLop ? _user.MaDonVi : (maLop != null && lops.Contains(maLop) ? maLop : lops[0]);
        tab = tab == "gui" ? "gui" : "nhap";
        var tu = _truyVan.Now.AddDays(-30);
        var cuaLop = await _truyVan.TrongPhamViAsync(d => d.HocVien!.MaLop == lop && d.LoaiDon != LoaiDon.ThiNgoaiNgu);
        var nhap = cuaLop.Where(i => i.TrangThai == TrangThaiDangKy.Nhap).OrderBy(i => i.DangKy.NgayLap).ToList();
        var daGui = cuaLop.Where(i => i.TrangThai != TrangThaiDangKy.Nhap && i.DangKy.TgDi >= tu).OrderByDescending(i => i.DangKy.TgDi).ToList();
        var ds = tab == "gui" ? daGui : nhap;
        await _truyVan.NapLyDoTuChoiAsync(ds);
        return new DanhSachDeNghiIndexViewModel
        {
            MaLop = lop,
            TenLop = cay.Ten(lop),
            TenDaiDoi = cay.TenDaiDoi(lop),
            QuanSoLop = await _db.HocViens.CountAsync(h => h.MaLop == lop),
            ChiTieu = await _quyTac.ChiTieuLopAsync(lop, DateOnly.FromDateTime(_truyVan.Now)),
            CacLop = _user.LaLop ? Array.Empty<SelectListItem>() : lops.Select(l => new SelectListItem(cay.Ten(l), l, l == lop)).ToList(),
            Tab = tab,
            SoNhap = nhap.Count,
            SoDaGui = daGui.Count,
            DangKys = ds,
            DuocSua = tab == "nhap" && _user.LaLop && await _quyen.DuocCapNhatAsync(MaMoDun.M04)
        };
    }

    public async Task<KetQua> GuiDanhSachAsync()
    {
        if (!_user.LaLop)
        {
            return KetQua.Fail("Chỉ tài khoản lớp gửi được đơn.");
        }
        var nhap = (await _truyVan.TrongPhamViAsync(d => d.HocVien!.MaLop == _user.MaDonVi && d.TrangThaiDuyet == TrangThaiDuyet.Nhap
                                                       && d.LoaiDon != LoaiDon.ThiNgoaiNgu)).ToList();
        if (nhap.Count == 0)
        {
            return KetQua.Fail("Lớp không có đơn nháp nào.");
        }
        var loi = new List<string>();
        foreach (var i in nhap)
        {
            var kt = await _quyTac.KiemTraAsync(i.DangKy);
            loi.AddRange(kt.Loi.Select(e => $"{i.HocVien.HoTen}: {e}"));
        }
        if (loi.Count > 0)
        {
            return KetQua.Fail(loi, "Chưa thể gửi. Cần sửa các đơn sau:");
        }
        foreach (var i in nhap)
        {
            if (i.DangKy.LoaiDon == LoaiDon.RaNgoai)
            {
                var r = await _db.RaNgoais.FirstAsync(x => x.MaRaNgoai == i.DangKy.RaNgoai!.MaRaNgoai);
                r.TrangThaiDuyet = TrangThaiDuyet.ChoDaiDoi;
            }
            else
            {
                var t = await _db.TranhThus.FirstAsync(x => x.SoGiayNp == i.DangKy.TranhThu!.SoGiayNp);
                t.TrangThaiDuyet = TrangThaiDuyet.ChoDaiDoi;
            }
            var (bang, khoa) = i.DangKy.BanGhiDuyet;
            _nhatKy.Ghi("Gửi đại đội", bang, khoa, new { trangthai_duyet = 0 }, new { trangthai_duyet = 1 });
        }
        await _db.SaveChangesAsync();
        var cay = await _phamVi.CayAsync();
        return KetQua.Ok($"Đã gửi {nhap.Count} đơn lên {cay.TenDaiDoi(_user.MaDonVi)}.");
    }

    /// <summary>Đơn nháp thuộc lớp của tài khoản (chỉ tài khoản lớp được sửa).</summary>
    private async Task<DangKyInfo?> NhapCuaToiAsync(string? maDk)
    {
        if (!_user.LaLop || string.IsNullOrEmpty(maDk))
        {
            return null;
        }
        var i = await _truyVan.MotAsync(maDk);
        return i != null && i.MaLop == _user.MaDonVi && i.TrangThai == TrangThaiDangKy.Nhap && i.DangKy.LoaiDon != LoaiDon.ThiNgoaiNgu ? i : null;
    }

    public async Task<DangKyFormViewModel?> FormAsync(string? maDk)
    {
        if (!_user.LaLop)
        {
            return null;
        }
        var vm = new DangKyFormViewModel();
        if (!string.IsNullOrEmpty(maDk))
        {
            var i = await NhapCuaToiAsync(maDk);
            if (i == null)
            {
                return null;
            }
            var dk = i.DangKy;
            vm.MaDk = dk.MaDk;
            vm.MaHv = dk.MaHv;
            vm.LoaiChon = MaLoaiRaNgoai.LaTranhThu(dk.MaLoai) ? "TT" : dk.MaLoai;
            vm.NoiDen = dk.NoiDen;
            if (dk.LoaiDon == LoaiDon.TranhThu)
            {
                var phan = dk.NoiDen.Split(',', 2);
                var tinh = (await _tinh.DanhSachAsync()).FirstOrDefault(t => t.TenTinh == phan[0].Trim());
                if (tinh != null)
                {
                    vm.MaTinh = tinh.MaTinh;
                    vm.NoiDen = phan.Length > 1 ? phan[1].Trim() : string.Empty;
                }
            }
            vm.TgDi = dk.TgDi;
            vm.TgVe = dk.TgVe;
            vm.LyDo = dk.LyDo;
        }
        await NapLuaChonAsync(vm);
        return vm;
    }

    public async Task NapLuaChonAsync(DangKyFormViewModel vm)
    {
        var lop = _user.MaDonVi;
        var hvs = await _db.HocViens.AsNoTracking().Where(h => h.MaLop == lop).OrderBy(h => h.MaHv).ToListAsync();
        var cay = await _phamVi.CayAsync();
        var dd = cay.DaiDoiCua(lop)?.MaDv;
        var kgs = _quyTac.QuyDinh.CacKhungGio().Where(k => k.MaDv == null || k.MaDv == dd).ToList();
        string KhungGioCua(LoaiDon loai, Func<byte, bool> thu) => string.Join(", ", kgs.Where(k => k.LoaiDon == loai && thu(k.Thu))
            .GroupBy(k => k.Thu).Select(g => g.FirstOrDefault(k => k.MaDv != null) ?? g.First()).OrderBy(k => k.Thu)
            .Select(k => $"{KhungGio.TenThu(k.Thu)} {k.GioRa:HH\\:mm}-{k.GioVao:HH\\:mm}{(k.MaDv != null ? " (đại đội)" : "")}")
            .Distinct());
        vm.CacHocVien = hvs.Select(h => new SelectListItem($"{h.MaHv} - {h.HoTen}", h.MaHv, h.MaHv == vm.MaHv)).ToList();
        vm.CacLoai = LoaiTrenForm.Select(l => new SelectListItem(l.Ten, l.Ma, l.Ma == vm.LoaiChon)).ToList();
        vm.CacTinh = (await _tinh.DanhSachAsync()).Select(t => new SelectListItem($"{t.TenTinh} ({t.KhuVuc.Ten().ToLowerInvariant()})", t.MaTinh, t.MaTinh == vm.MaTinh)).ToList();
        vm.TenLop = cay.Ten(lop);
        vm.GoiY = new
        {
            loai = LoaiRaNgoai.TatCa.Where(l => l.LoaiDon != LoaiDon.ThiNgoaiNgu).ToDictionary(l => l.MaLoai, l => new
            {
                ten = l.TenLoai,
                cap = l.CapDuyet.Ten(),
                khungGio = l.MaLoai switch
                {
                    MaLoaiRaNgoai.NgayNghi => KhungGioCua(LoaiDon.RaNgoai, t => t >= 7),
                    MaLoaiRaNgoai.GioNghi => KhungGioCua(LoaiDon.RaNgoai, t => t < 7),
                    _ => KhungGioCua(LoaiDon.TranhThu, _ => true)
                },
                gioiHan = l.GioiHanThang
            })
        };
    }

    private static object AnhChup(DangKy d) => new { d.MaHv, loai = d.MaLoai, d.NoiDen, d.TgDi, d.TgVe, d.LyDo };

    /// <summary>Số giấy nghỉ phép mới: NP{năm}-{đại đội}-{thứ tự}.</summary>
    private async Task<string> SoGiayNpMoiAsync()
    {
        var cay = await _phamVi.CayAsync();
        var dd = cay.DaiDoiCua(_user.MaDonVi)?.MaDv ?? _user.MaDonVi;
        var tienTo = $"NP{_truyVan.Now:yy}-{(dd.Length > 1 ? dd[1..] : dd)}-";
        var daCo = await _db.TranhThus.Where(t => t.SoGiayNp.StartsWith(tienTo)).Select(t => t.SoGiayNp).ToListAsync();
        var cuoi = daCo.Select(s => int.TryParse(s[tienTo.Length..], out var n) ? n : 0).DefaultIfEmpty(0).Max();
        return tienTo + (cuoi + 1).ToString("0000");
    }

    public async Task<KetQua<string>> LuuAsync(DangKyFormViewModel vm)
    {
        if (!_user.LaLop)
        {
            return KetQua<string>.Fail("Chỉ tài khoản lớp lập được đơn.");
        }
        DangKyInfo? cu = null;
        if (!string.IsNullOrEmpty(vm.MaDk))
        {
            cu = await NhapCuaToiAsync(vm.MaDk);
            if (cu == null)
            {
                return KetQua<string>.Fail("Đơn đã gửi hoặc không thuộc lớp của bạn, không sửa được.");
            }
        }
        var hv = await _db.HocViens.AsNoTracking().FirstOrDefaultAsync(h => h.MaHv == vm.MaHv && h.MaLop == _user.MaDonVi);
        if (hv == null)
        {
            return KetQua<string>.Fail("Học viên không thuộc lớp.");
        }
        var laTranhThu = vm.LoaiChon == "TT";
        if (!laTranhThu && vm.LoaiChon is not (MaLoaiRaNgoai.NgayNghi or MaLoaiRaNgoai.GioNghi))
        {
            return KetQua<string>.Fail("Loại ra ngoài không hợp lệ.");
        }
        var noiDen = vm.NoiDen!.Trim();
        if (laTranhThu)
        {
            var tinh = await _tinh.TimAsync(vm.MaTinh);
            if (tinh == null)
            {
                return KetQua<string>.Fail("Tranh thủ phải chọn tỉnh, thành về.");
            }
            noiDen = $"{tinh.TenTinh}, {noiDen}";
        }
        var data = new DangKy
        {
            MaDk = vm.MaDk ?? string.Empty, MaHv = hv.MaHv, HocVien = hv, NoiDen = noiDen,
            TgDi = ThoiGian.CatGiay(vm.TgDi!.Value), TgVe = ThoiGian.CatGiay(vm.TgVe!.Value), LyDo = vm.LyDo!.Trim(),
            LoaiDon = laTranhThu ? LoaiDon.TranhThu : LoaiDon.RaNgoai,
            KhuVuc = TinhThanhService.KhuVucTheoDiaDiem(noiDen)
        };
        if (!laTranhThu)
        {
            data.RaNgoai = new RaNgoai { LoaiRaNgoai = vm.LoaiChon == MaLoaiRaNgoai.GioNghi ? LoaiRaNgoaiMa.GioNghi : LoaiRaNgoaiMa.NgayNghi };
        }
        var kt = await _quyTac.KiemTraAsync(data);
        if (kt.Loi.Count > 0)
        {
            return new KetQua<string> { ThongBao = "Đơn chưa đạt điều kiện.", Loi = kt.Loi };
        }
        if (kt.CanhBao.Count > 0 && !vm.XacNhanCanhBao)
        {
            return new KetQua<string> { ThongBao = "Cần xác nhận cảnh báo.", CanhBao = kt.CanhBao };
        }

        var now = _truyVan.Now;
        var tenNd = await TenNguoiDungAsync();
        // Sửa mà giữ nguyên loại bảng: cập nhật tại chỗ. Đổi giữa ra ngoài và tranh thủ: xóa dòng cũ, tạo dòng ở bảng mới.
        if (cu != null && cu.DangKy.LoaiDon == data.LoaiDon)
        {
            if (data.LoaiDon == LoaiDon.RaNgoai)
            {
                var r = await _db.RaNgoais.FirstAsync(x => x.MaRaNgoai == cu.DangKy.RaNgoai!.MaRaNgoai);
                r.MaHv = hv.MaHv; r.LoaiRaNgoai = data.RaNgoai!.LoaiRaNgoai; r.DiaDiem = noiDen; r.TgRa = data.TgDi; r.TgVao = data.TgVe; r.LyDo = data.LyDo;
            }
            else
            {
                var t = await _db.TranhThus.FirstAsync(x => x.SoGiayNp == cu.DangKy.TranhThu!.SoGiayNp);
                t.MaHv = hv.MaHv; t.DiaDiem = noiDen; t.TgNghi = data.TgDi; t.TgTraPhep = data.TgVe; t.LyDo = data.LyDo;
            }
            var (bang, khoa) = cu.DangKy.BanGhiDuyet;
            _nhatKy.Ghi("Sửa", bang, khoa, AnhChup(cu.DangKy), AnhChup(data));
            await _db.SaveChangesAsync();
            return KetQua<string>.Ok(cu.DangKy.MaDk, "Đã lưu đơn.");
        }
        if (cu != null)
        {
            await XoaGocAsync(cu.DangKy);
        }
        string ma;
        if (data.LoaiDon == LoaiDon.RaNgoai)
        {
            var r = new RaNgoai
            {
                MaHv = hv.MaHv, LoaiRaNgoai = data.RaNgoai!.LoaiRaNgoai, NgayDk = now, TgRa = data.TgDi, TgVao = data.TgVe, DiaDiem = noiDen,
                LyDo = data.LyDo, TrangThaiDuyet = TrangThaiDuyet.Nhap, MaNd = _user.MaNd, TenNd = tenNd
            };
            _db.RaNgoais.Add(r);
            await _db.SaveChangesAsync();
            ma = DangKy.KhoaRaNgoai(r.MaRaNgoai);
            await _nhatKy.GhiNgayAsync("Thêm", "RANGOAI", r.MaRaNgoai, null, AnhChup(data));
        }
        else
        {
            var t = new TranhThu
            {
                SoGiayNp = await SoGiayNpMoiAsync(), MaHv = hv.MaHv, NgayLap = now, TgNghi = data.TgDi, TgTraPhep = data.TgVe, DiaDiem = noiDen,
                LyDo = data.LyDo, TrangThaiDuyet = TrangThaiDuyet.Nhap, MaNd = _user.MaNd, TenNd = tenNd
            };
            _db.TranhThus.Add(t);
            _nhatKy.Ghi("Thêm", "TRANHTHU", t.SoGiayNp, null, AnhChup(data));
            await _db.SaveChangesAsync();
            ma = DangKy.KhoaTranhThu(t.SoGiayNp);
        }
        return KetQua<string>.Ok(ma, cu == null ? $"Đã thêm đơn của {hv.HoTen}." : "Đã lưu đơn.");
    }

    private async Task<string> TenNguoiDungAsync() =>
        await _db.NguoiDungs.Where(n => n.Id == _user.MaNd).Select(n => n.TenNd).FirstOrDefaultAsync() ?? _user.TenDangNhap;

    private async Task XoaGocAsync(DangKy dk)
    {
        if (dk.LoaiDon == LoaiDon.RaNgoai)
        {
            _db.RaNgoais.Remove(await _db.RaNgoais.FirstAsync(x => x.MaRaNgoai == dk.RaNgoai!.MaRaNgoai));
        }
        else
        {
            _db.TranhThus.Remove(await _db.TranhThus.FirstAsync(x => x.SoGiayNp == dk.TranhThu!.SoGiayNp));
        }
        var (bang, khoa) = dk.BanGhiDuyet;
        _nhatKy.Ghi("Xóa", bang, khoa, AnhChup(dk));
    }

    public async Task<KetQua> XoaAsync(string maDk)
    {
        var i = await NhapCuaToiAsync(maDk);
        if (i == null)
        {
            return KetQua.Fail("Chỉ xóa được đơn nháp của lớp.");
        }
        await XoaGocAsync(i.DangKy);
        await _db.SaveChangesAsync();
        return KetQua.Ok($"Đã xóa đơn của {i.HocVien.HoTen}.");
    }

    public async Task<ChiTietDangKyViewModel?> ChiTietAsync(string maDk)
    {
        var info = await _truyVan.MotAsync(maDk, kiemTraPhamVi: _user.NhomQuyen != NhomQuyenMa.VeBinh);
        if (info == null)
        {
            return null;
        }
        var cay = await _phamVi.CayAsync();
        var dk = info.DangKy;
        var qt = new List<(DateTime, string, bool)>();
        var (bang, khoa) = dk.BanGhiDuyet;
        // Thời điểm duyệt và lý do không có cột riêng trong ERD: đọc từ nhật ký hoạt động của bản ghi.
        var nk = await _db.NhatKys.AsNoTracking().Include(n => n.NguoiDung)
            .Where(n => n.BangTacDong == bang && n.KhoaBanGhi == khoa && (n.HanhDong == "Duyệt" || n.HanhDong == "Không duyệt" || n.HanhDong == "Gửi đại đội" || n.HanhDong == "Gửi Học viện"))
            .OrderBy(n => n.MaNk).ToListAsync();
        if (dk.LoaiDon == LoaiDon.ThiNgoaiNgu)
        {
            var cv = dk.ThiNgoaiNgu!.CongVan;
            qt.Add((dk.NgayLap, $"Có tên trong công văn số {dk.ThiNgoaiNgu.SoCongVan} của {cay.Ten(cv?.MaDvDeNghi)}, {dk.TenNd} lập", true));
        }
        else
        {
            qt.Add((dk.NgayLap, $"{cay.Ten(info.MaLop)} lập đơn ({dk.TenNd})" + (dk.TranhThu != null ? $", giấy nghỉ phép số {dk.TranhThu.SoGiayNp}" : ""), true));
        }
        foreach (var n in nk)
        {
            var lyDo = NhatKyService.LyDoCua(n.GiaTriMoi);
            var ten = n.NguoiDung?.UserName ?? string.Empty;
            qt.Add((n.Tg, $"{n.HanhDong}, {ten}{(string.IsNullOrEmpty(lyDo) ? "" : " - " + lyDo)}", n.HanhDong != "Không duyệt"));
        }
        foreach (var p in info.PheDuyets)
        {
            if (!qt.Any(q => q.Item2.Contains(p.NguoiKy)))
            {
                qt.Add((dk.NgayLap, $"{p.Cap.Ten()} ký: {p.NguoiKy}", p.KetQua == KetQuaDuyet.DongY));
            }
        }
        if (info.CapGiay != null)
        {
            qt.Add((info.CapGiay.TgCap, $"Phát vé số {info.CapGiay.SoGiay}{(info.SoGiayTranhThu != null ? ", kèm giấy nghỉ phép số " + info.SoGiayTranhThu : "")}, {info.CapGiay.NguoiCap}", true));
        }
        if (info.Ra != null)
        {
            qt.Add((info.Ra.TgGhi, $"Ra cổng, {info.Ra.NguoiGhi}", true));
        }
        if (info.Vao != null)
        {
            qt.Add((info.Vao.TgGhi, $"Vào cổng, {info.Vao.NguoiGhi}", true));
        }
        if (dk.LuotCoMat is { } cm)
        {
            qt.Add((cm.TgGhi, "Có mặt ở đại đội" + (dk.CapGiays.Count > 0 ? ", thu vé" : "") + (info.PhutMuon > 0 ? $", muộn {ThoiGian.ThoiLuong(info.PhutMuon)}" : string.Empty), info.PhutMuon == 0));
        }
        var maLuots = dk.LuotRaVaos.Select(l => l.MaLuot).ToList();
        var vps = await _db.ViPhams.AsNoTracking().Where(v => v.MaLuot != null && maLuots.Contains(v.MaLuot.Value)).ToListAsync();
        qt.AddRange(vps.Select(v => (v.Tg, $"Vi phạm: {v.TenViPham} ({v.MucDo.Ten().ToLowerInvariant()}), {v.TenNd}", false)));
        return new ChiTietDangKyViewModel { Info = info, TenLop = cay.Ten(info.MaLop), TenDaiDoi = cay.TenDaiDoi(info.MaLop), QuaTrinh = qt.OrderBy(q => q.Item1).ToList() };
    }
}
