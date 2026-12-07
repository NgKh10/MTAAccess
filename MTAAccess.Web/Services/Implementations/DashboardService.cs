using MTAAccess.Web.Models.NghiepVu;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Services.Implementations;

public sealed class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _db;
    private readonly INguoiDungHienTai _user;
    private readonly IPhamViService _phamVi;
    private readonly IPhanQuyenService _quyen;
    private readonly IDangKyTruyVanService _truyVan;
    private readonly ISaoLuuService _saoLuu;

    public DashboardService(ApplicationDbContext db, INguoiDungHienTai user, IPhamViService phamVi, IPhanQuyenService quyen,
        IDangKyTruyVanService truyVan, ISaoLuuService saoLuu)
    {
        _db = db;
        _user = user;
        _phamVi = phamVi;
        _quyen = quyen;
        _truyVan = truyVan;
        _saoLuu = saoLuu;
    }

    public async Task<DashboardViewModel> TrangLamViecAsync()
    {
        var now = _truyVan.Now;
        var n = _user.NhomQuyen;
        var mine = n == NhomQuyenMa.QuanTri ? new List<DangKyInfo>() : await _truyVan.TrongPhamViAsync(d => d.TgDi >= now.AddDays(-45) || d.TgVe >= now.AddDays(-1));
        int Dem(TrangThaiDangKy t) => mine.Count(i => i.TrangThai == t);
        var viec = new List<CongViec>();
        async Task Them(string noiDung, int soLuong, string moDun, string controller, string? tab = null)
        {
            if (await _quyen.DuocXemAsync(moDun))
            {
                viec.Add(new CongViec(noiDung, soLuong.ToString(), soLuong > 0, controller, tab));
            }
        }
        switch (n)
        {
            case NhomQuyenMa.Lop:
                await Them("Đơn đang lập, chưa gửi Đại đội", mine.Count(i => i.TrangThai == TrangThaiDangKy.Nhap), MaMoDun.M04, "DanhSachDeNghi");
                await Them("Đăng ký của lớp đang chờ các cấp xét duyệt", mine.Count(i => i.TrangThai.LaChoDuyet()), MaMoDun.M04, "DanhSachDeNghi");
                await Them("Đăng ký của lớp không được duyệt (7 ngày gần nhất)", mine.Count(i => i.TrangThai == TrangThaiDangKy.KhongDuyet && i.DangKy.NgayLap >= now.AddDays(-7)), MaMoDun.M04, "DanhSachDeNghi");
                break;
            case NhomQuyenMa.DaiDoi:
                var lops = await _phamVi.LopCuaToiAsync();
                await Them("Đăng ký chờ Đại đội xét duyệt", Dem(TrangThaiDangKy.ChoDaiDoi), MaMoDun.M05, "XetDuyet");
                await Them("Đã duyệt, chưa phát vé", Dem(TrangThaiDangKy.DaDuyet), MaMoDun.M08, "CapGiay");
                await Them("Học viên đã vào cổng, chờ xác nhận có mặt", Dem(TrangThaiDangKy.DaVaoChuaCoMat), MaMoDun.M08, "CapGiay", "comat");
                await Them("Học viên quá giờ chưa vào", Dem(TrangThaiDangKy.QuaGio), MaMoDun.M11, "ViPham");
                var tuan = now.Date.AddDays(-7);
                await Them("Vi phạm ghi nhận trong 7 ngày", await _db.ViPhams.CountAsync(v => v.Tg >= tuan && lops.Contains(v.HocVien!.MaLop)), MaMoDun.M11, "ViPham", "vp");
                break;
            case NhomQuyenMa.TieuDoan:
                await Them("Đăng ký chờ Tiểu đoàn phê duyệt", Dem(TrangThaiDangKy.ChoTieuDoan), MaMoDun.M07, "PheDuyet");
                await Them("Đăng ký chờ Học viện phê duyệt", Dem(TrangThaiDangKy.ChoHocVien), MaMoDun.M06, "TongHop");
                await Them("Đơn thi ngoại ngữ chưa có công văn", mine.Count(i => i.TrangThai == TrangThaiDangKy.ChoHocVien && !i.DungVe && i.SoCongVan == null), MaMoDun.M06, "TongHop");
                await Them("Học viên quá giờ chưa vào", Dem(TrangThaiDangKy.QuaGio), MaMoDun.M11, "ViPham");
                break;
            case NhomQuyenMa.HocVien:
                await Them("Đăng ký chờ Học viện phê duyệt", Dem(TrangThaiDangKy.ChoHocVien), MaMoDun.M07, "PheDuyet");
                await Them("Học viên quá giờ chưa vào", Dem(TrangThaiDangKy.QuaGio), MaMoDun.M11, "ViPham");
                break;
            case NhomQuyenMa.VeBinh:
                await Them("Học viên đang ở ngoài", Dem(TrangThaiDangKy.DangONgoai) + Dem(TrangThaiDangKy.QuaGio), MaMoDun.M09, "LuotRaVao");
                await Them("Trong đó quá giờ chưa vào", Dem(TrangThaiDangKy.QuaGio), MaMoDun.M09, "LuotRaVao");
                await Them("Được phép ra, chưa ra cổng", Dem(TrangThaiDangKy.DaCapGiay), MaMoDun.M09, "LuotRaVao");
                break;
            case NhomQuyenMa.QuanTri:
                var nowOff = new DateTimeOffset(now);
                var tks = await _db.NguoiDungs.AsNoTracking().Where(t => t.LockoutEnd != null).ToListAsync();
                await Them("Tài khoản đang bị khóa", tks.Count(t => t.LockoutEnd > nowOff), MaMoDun.M01, "TaiKhoan");
                await Them("Đăng nhập thất bại trong 24 giờ", await _db.NhatKys.CountAsync(r => r.HanhDong == "Đăng nhập thất bại" && r.Tg >= now.AddDays(-1)), MaMoDun.M14, "NhatKy", "dn");
                var bk = _saoLuu.DanhSach().FirstOrDefault();
                viec.Add(new CongViec("Bản sao lưu gần nhất", bk == null ? "chưa có" : ThoiGian.NgayGio(bk.Tg), false, "SaoLuu"));
                break;
        }

        var homNay = now.Date;
        var raNgoai = mine.Where(i => i.DangKy.TgDi.Date <= homNay && i.DangKy.TgVe.Date >= homNay && i.DaDuocDuyet)
            .OrderBy(i => i.DangKy.TgVe).ToList();
        var cay = await _phamVi.CayAsync();
        return new DashboardViewModel
        {
            TenDonVi = _user.TenDonVi,
            HomNay = now,
            CongViec = viec,
            LaQuanTri = n == NhomQuyenMa.QuanTri,
            RaNgoaiTrongNgay = raNgoai,
            ThaoTacGanDay = n == NhomQuyenMa.QuanTri ? await _db.NhatKys.AsNoTracking().Include(x => x.NguoiDung).OrderByDescending(x => x.MaNk).Take(10).ToListAsync() : Array.Empty<NhatKy>(),
            TenLop = cay.TatCa.ToDictionary(d => d.MaDv, d => d.TenDv)
        };
    }

    public async Task<IReadOnlyDictionary<string, int>> DemTrenMenuAsync()
    {
        var kq = new Dictionary<string, int>();
        if (!_user.DaDangNhap || _user.NhomQuyen == NhomQuyenMa.QuanTri)
        {
            return kq;
        }
        var now = _truyVan.Now;
        var mine = await _truyVan.TrongPhamViAsync(d => d.TgVe >= now.AddDays(-30));
        var cap = _user.CapDuyet;
        kq[MaMoDun.M05] = mine.Count(i => i.TrangThai == TrangThaiDangKy.ChoDaiDoi);
        kq[MaMoDun.M07] = cap is CapDonVi.TieuDoan or CapDonVi.HocVien ? mine.Count(i => i.TrangThai == HienThi.ChoCap(cap.Value)) : 0;
        kq[MaMoDun.M08] = mine.Count(i => i.TrangThai is TrangThaiDangKy.DaDuyet or TrangThaiDangKy.DaVaoChuaCoMat);
        kq[MaMoDun.M09] = (await _truyVan.TatCaAsync(d => d.TgVe >= now.AddDays(-30) && d.TgVe < now)).Count(i => i.TrangThai == TrangThaiDangKy.QuaGio);
        return kq;
    }
}
