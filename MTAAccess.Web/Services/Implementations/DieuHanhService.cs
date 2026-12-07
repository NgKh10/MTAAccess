using MTAAccess.Web.Models.NghiepVu;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Services.Implementations;

/// <summary>
/// M13. Kế hoạch là các đăng ký đã được duyệt, thực tế là lượt ra vào tại cổng; quyết định dựa trên độ lệch giữa hai phân hệ.
/// </summary>
public sealed class DieuHanhService : IDieuHanhService
{
    private static readonly string[] ThamSoSuaDuoc =
        [MaThamSo.SoViPham30Ngay, MaThamSo.SoLanVeMuon60Ngay, MaThamSo.TyLeVeMuonCanhBao, MaThamSo.TonGiayToiThieu];

    private static readonly Dictionary<string, string> MoTaThamSo = new()
    {
        [MaThamSo.SoViPham30Ngay] = "Số vi phạm trong 30 ngày để không đề nghị duyệt",
        [MaThamSo.SoLanVeMuon60Ngay] = "Số lần về muộn trong 60 ngày để cảnh báo",
        [MaThamSo.TyLeVeMuonCanhBao] = "Tỷ lệ về muộn của đơn vị để cảnh báo (%)",
        [MaThamSo.TonGiayToiThieu] = "Số vé tối thiểu còn trong tủ đại đội"
    };

    private readonly ApplicationDbContext _db;
    private readonly INguoiDungHienTai _user;
    private readonly IPhamViService _phamVi;
    private readonly IPhanQuyenService _quyen;
    private readonly IDangKyTruyVanService _truyVan;
    private readonly IQuyTacService _quyTac;
    private readonly INhatKyService _nhatKy;

    public DieuHanhService(ApplicationDbContext db, INguoiDungHienTai user, IPhamViService phamVi, IPhanQuyenService quyen,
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

    public async Task<DieuHanhViewModel> TongQuanAsync()
    {
        var p = await _quyTac.ThamSoAsync();
        var now = _truyVan.Now;
        var cay = await _phamVi.CayAsync();
        var ws = ThoiGian.DauTuan(now);
        var tuans = new[] { -3, -2, -1, 0 }.Select(k => ws.AddDays(7 * k)).ToList();
        var mine = await _truyVan.TrongPhamViAsync(d => d.TgDi >= tuans[0]);
        var nguong = p.GetValueOrDefault(MaThamSo.TyLeVeMuonCanhBao, 10);

        // 1. Đối chiếu kế hoạch – thực tế theo tuần (Chỉ huy Đại đội xem theo lớp, cấp trên xem theo đại đội).
        var donVi = _user.NhomQuyen == NhomQuyenMa.DaiDoi ? cay.LopCua(_user.MaDonVi) : cay.CacDaiDoi().Where(d => cay.ThuocVe(d.MaDv, _user.MaDonVi)).ToList();
        var doiChieu = donVi.Select(u =>
        {
            var o = tuans.Select(t =>
            {
                var l = mine.Where(i => i.DangKy.TgDi >= t && i.DangKy.TgDi < t.AddDays(7) && i.DangKy.TgDi <= now && cay.ThuocVe(i.MaLop, u.MaDv) && i.DaDuocDuyet).ToList();
                return new DongDoiChieuTuan(l.Count, l.Count(i => i.Ra != null), l.Count(i => i.PhutMuon > 0 || i.TrangThai == TrangThaiDangKy.QuaGio));
            }).ToList();
            double TyLe(DongDoiChieuTuan c) => c.ThucTe == 0 ? 0 : c.VeMuon * 100.0 / c.ThucTe;
            return new DongDoiChieuDonVi(u.TenDv, o, TyLe(o[^2]) > nguong || TyLe(o[^1]) > nguong);
        }).ToList();

        // 2. Cảnh báo.
        var canhBao = new List<DongCanhBao>();
        foreach (var i in (await _truyVan.TrongPhamViAsync()).Where(i => i.TrangThai == TrangThaiDangKy.QuaGio))
        {
            canhBao.Add(new DongCanhBao("Cao", $"{i.HocVien.HoTen} ({cay.Ten(i.MaLop)}) quá giờ chưa vào {ThoiGian.ThoiLuong(i.PhutQuaGio)}", "Liên lạc với học viên, báo cáo chỉ huy cấp trên"));
        }
        // Chỉ tiêu vé theo ngày của từng lớp (ngày mai) và tủ vé đại đội so với định mức.
        var ngayMai = DateOnly.FromDateTime(now).AddDays(1);
        foreach (var l in await _phamVi.LopCuaToiAsync())
        {
            var ct = await _quyTac.ChiTieuLopAsync(l, ngayMai);
            if (ct.GioiHan > 0 && ct.DaDung > ct.GioiHan)
            {
                canhBao.Add(new DongCanhBao("Trung bình", $"{cay.Ten(l)}: ngày {ngayMai:dd/MM} đã đăng ký {ct.DaDung}/{ct.GioiHan} vé", "Xem xét lại danh sách đề nghị"));
            }
        }
        var tonToiThieu = p.GetValueOrDefault(MaThamSo.TonGiayToiThieu, 5);
        foreach (var d in cay.CacDaiDoi().Where(d => cay.ThuocVe(d.MaDv, _user.MaDonVi)))
        {
            var dm = await _quyTac.DinhMucVeAsync(d.MaDv);
            if (dm.ConThieu > 0)
            {
                canhBao.Add(new DongCanhBao("Thấp", $"{d.TenDv}: có {dm.HienCo}/{dm.DinhMuc} vé theo định mức", "Bổ sung vé theo định mức năm học"));
            }
            else if (dm.TrongTu < tonToiThieu && dm.DinhMuc >= tonToiThieu)
            {
                canhBao.Add(new DongCanhBao("Thấp", $"{d.TenDv}: còn {dm.TrongTu} vé trong tủ", "Đôn đốc thu hồi vé đã phát"));
            }
        }
        var lops = await _phamVi.LopCuaToiAsync();
        var tu30 = now.AddDays(-30);
        var lap = await _db.ViPhams.Where(v => v.Tg >= tu30 && lops.Contains(v.HocVien!.MaLop)).GroupBy(v => new { v.MaHv, v.HocVien!.HoTen, v.HocVien.MaLop })
            .Select(g => new { g.Key.MaHv, g.Key.HoTen, g.Key.MaLop, N = g.Count() }).ToListAsync();
        foreach (var x in lap.Where(x => x.N >= p.GetValueOrDefault(MaThamSo.SoViPham30Ngay, 2)).OrderByDescending(x => x.N))
        {
            canhBao.Add(new DongCanhBao("Trung bình", $"{x.HoTen} ({cay.Ten(x.MaLop)}) có {x.N} vi phạm trong 30 ngày", "Tạm dừng xét duyệt ra ngoài, giáo dục tại đơn vị"));
        }

        // 3. Đề xuất cho các đăng ký đang chờ.
        var cho = (await _truyVan.TrongPhamViAsync()).Where(i => i.TrangThai.LaChoDuyet()).ToList();
        var deXuat = new List<DangKyChoDuyet>();
        foreach (var i in cho)
        {
            deXuat.Add(new DangKyChoDuyet(i, await _quyTac.DeXuatAsync(i.DangKy), cay.Ten(i.MaLop), cay.TenDaiDoi(i.MaLop)));
        }

        return new DieuHanhViewModel
        {
            CacTuan = tuans,
            DoiChieu = doiChieu,
            NguongVeMuon = nguong,
            CanhBao = canhBao,
            ThamSo = ThamSoSuaDuoc.Where(p.ContainsKey).Select(m => new DongThamSo(m, MoTaThamSo[m], p[m])).ToList(),
            DeXuat = deXuat.OrderByDescending(x => x.DeXuat.Muc).ToList(),
            DuocSuaThamSo = await _quyen.DuocCapNhatAsync(MaMoDun.M13)
        };
    }

    public async Task<KetQua> CapNhatThamSoAsync(IDictionary<string, int> giaTri)
    {
        var doi = 0;
        foreach (var (ma, v) in giaTri)
        {
            if (!ThamSoSuaDuoc.Contains(ma))
            {
                continue;
            }
            if (v < 0 || v > 1000 || (ma == MaThamSo.TyLeVeMuonCanhBao && v > 100))
            {
                return KetQua.Fail("Giá trị tham số không hợp lệ.");
            }
            // ERD không có bảng tham số: ngưỡng nằm ở appsettings.json (QuyDinh:ThamSo), sửa ở đây có hiệu lực tới khi khởi động lại.
            var bang = _quyTac.QuyDinh.ThamSo;
            if (bang.TryGetValue(ma, out var cu) && cu == v)
            {
                continue;
            }
            _nhatKy.Ghi("Sửa", "QUYDINH", ma, cu, v);
            bang[ma] = v;
            doi++;
        }
        await _db.SaveChangesAsync();
        return KetQua.Ok(doi == 0 ? "Không có thay đổi." : $"Đã cập nhật {doi} ngưỡng (có hiệu lực tới khi khởi động lại; muốn giữ lâu dài thì sửa QuyDinh:ThamSo trong appsettings.json).");
    }
}
