using MTAAccess.Web.Models.NghiepVu;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Services.Implementations;

public sealed class XetDuyetService : IXetDuyetService
{
    private readonly ApplicationDbContext _db;
    private readonly INguoiDungHienTai _user;
    private readonly IPhamViService _phamVi;
    private readonly IPhanQuyenService _quyen;
    private readonly IDangKyTruyVanService _truyVan;
    private readonly IQuyTacService _quyTac;
    private readonly INhatKyService _nhatKy;

    public XetDuyetService(ApplicationDbContext db, INguoiDungHienTai user, IPhamViService phamVi, IPhanQuyenService quyen,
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

    private async Task<IReadOnlyDictionary<string, string>> TenLopAsync() =>
        (await _phamVi.CayAsync()).TatCa.ToDictionary(d => d.MaDv, d => d.TenDv);

    private async Task<List<DangKyChoDuyet>> KemDeXuatAsync(IEnumerable<DangKyInfo> list)
    {
        var cay = await _phamVi.CayAsync();
        var kq = new List<DangKyChoDuyet>();
        foreach (var i in list)
        {
            kq.Add(new DangKyChoDuyet(i, await _quyTac.DeXuatAsync(i.DangKy), cay.Ten(i.MaLop), cay.TenDaiDoi(i.MaLop)));
        }
        return kq;
    }

    public async Task<XetDuyetIndexViewModel> TrangDaiDoiAsync(string tab, DateOnly? ngayDi)
    {
        var now = _truyVan.Now;
        var cay = await _phamVi.CayAsync();
        var ngay = ngayDi ?? DateOnly.FromDateTime(ThoiGian.DauTuan(now).AddDays(5));
        var vm = new XetDuyetIndexViewModel
        {
            Tab = tab, TenDonVi = _user.TenDonVi, NgayDi = ngay, TenLop = await TenLopAsync(), DuocDuyet = await _quyen.DuocCapNhatAsync(MaMoDun.M05),
            NguoiKy = await NguoiKyGanNhatAsync()
        };
        if (tab == "da")
        {
            var tu = now.AddDays(-14);
            var list = await _truyVan.TrongPhamViAsync(d => d.TgDi >= tu && d.PheDuyets.Any(p => p.Cap == CapDonVi.DaiDoi));
            return Copy(vm, daXet: list.OrderByDescending(i => i.DangKy.TgDi).ToList());
        }
        if (tab == "ds")
        {
            var tuNgay = ngay.ToDateTime(TimeOnly.MinValue);
            var denNgay = tuNgay.AddDays(1);
            var list = (await _truyVan.TrongPhamViAsync(d => d.TgDi >= tuNgay && d.TgDi < denNgay))
                .Where(i => i.TrangThai is not (TrangThaiDangKy.Nhap or TrangThaiDangKy.KhongDuyet or TrangThaiDangKy.ChoDaiDoi))
                .OrderBy(i => i.MaLop).ThenBy(i => i.HocVien.HoTen).ToList();
            return Copy(vm, danhSach: list);
        }
        var cho = (await _truyVan.TrongPhamViAsync()).Where(i => i.TrangThai == TrangThaiDangKy.ChoDaiDoi)
            .OrderBy(i => i.MaLop).ThenBy(i => i.DangKy.NgayLap).ToList();
        var chiTieu = new List<string>();
        foreach (var dd in cay.CacDaiDoi().Where(d => cay.ThuocVe(d.MaDv, _user.MaDonVi)))
        {
            var dm = await _quyTac.DinhMucVeAsync(dd.MaDv);
            chiTieu.Add($"{dd.TenDv}: quân số {dm.QuanSo}, năm thứ {dm.NamThu}, định mức {dm.DinhMuc} vé ({dm.TyLe:0.#}%), trong tủ {dm.TrongTu}, đang cấp {dm.DangCap}");
            foreach (var lop in cay.LopCua(dd.MaDv))
            {
                var ct = await _quyTac.ChiTieuLopAsync(lop.MaDv, ngay);
                var choLop = cho.Count(i => i.MaLop == lop.MaDv && i.DungVe && DateOnly.FromDateTime(i.DangKy.TgDi) <= ngay && DateOnly.FromDateTime(i.DangKy.TgVe) >= ngay);
                chiTieu.Add($"{lop.TenDv}, ngày {ngay:dd/MM}: {ct.DaDung}/{ct.GioiHan} chỉ tiêu (quân số {ct.QuanSo})" + (choLop > 0 ? $", trong đó {choLop} đơn đang chờ xét" : string.Empty));
            }
        }
        return Copy(vm, choXet: await KemDeXuatAsync(cho), chiTieu: chiTieu);
    }

    private static XetDuyetIndexViewModel Copy(XetDuyetIndexViewModel v, IReadOnlyList<DangKyChoDuyet>? choXet = null, IReadOnlyList<string>? chiTieu = null,
        IReadOnlyList<DangKyInfo>? daXet = null, IReadOnlyList<DangKyInfo>? danhSach = null) => new()
    {
        Tab = v.Tab, TenDonVi = v.TenDonVi, NgayDi = v.NgayDi, TenLop = v.TenLop, DuocDuyet = v.DuocDuyet, NguoiKy = v.NguoiKy,
        ChoXet = choXet ?? v.ChoXet, ChiTieuNgay = chiTieu ?? v.ChiTieuNgay, DaXet = daXet ?? v.DaXet, DanhSachNgay = danhSach ?? v.DanhSachNgay
    };

    /// <summary>Họ tên người ký lần gần nhất của tài khoản đơn vị (đọc từ nhật ký; gợi ý sẵn trên biểu mẫu quyết định).</summary>
    public async Task<string> NguoiKyGanNhatAsync() => await NguoiKyGanNhatAsync(_db, _user.MaNd);

    internal static async Task<string> NguoiKyGanNhatAsync(ApplicationDbContext db, int maNd)
    {
        var json = await db.NhatKys.AsNoTracking()
            .Where(n => n.MaNd == maNd && (n.HanhDong == "Duyệt" || n.HanhDong == "Không duyệt" || n.HanhDong == "Lập công văn"))
            .OrderByDescending(n => n.MaNk).Select(n => n.GiaTriMoi).FirstOrDefaultAsync();
        if (json == null)
        {
            return await db.NguoiDungs.Where(n => n.Id == maNd).Select(n => n.TenNd).FirstOrDefaultAsync() ?? string.Empty;
        }
        var i = json.IndexOf(NhatKyService.DauLyDo, StringComparison.Ordinal);
        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(i < 0 ? json : json[..i]);
            return doc.RootElement.TryGetProperty("nguoi_ky", out var v) ? v.GetString() ?? string.Empty : string.Empty;
        }
        catch (System.Text.Json.JsonException)
        {
            return string.Empty;
        }
    }

    public async Task<PheDuyetIndexViewModel> TrangCacCapAsync(string tab)
    {
        var cap = _user.CapDuyet;
        var canBo = await _phamVi.TenTaiKhoanAsync();
        var nguoiKy = await NguoiKyGanNhatAsync();
        var duocDuyet = await _quyen.DuocCapNhatAsync(MaMoDun.M07) && cap is CapDonVi.TieuDoan or CapDonVi.HocVien;
        if (cap == null)
        {
            return new PheDuyetIndexViewModel { Tab = tab, TenDonVi = _user.TenDonVi, TenTaiKhoan = canBo };
        }
        if (tab == "da")
        {
            var da = (await _truyVan.TrongPhamViAsync(d => d.PheDuyets.Any(p => p.Cap == cap))).OrderByDescending(i => i.DangKy.TgDi).Take(100).ToList();
            await _truyVan.NapLyDoTuChoiAsync(da);
            return new PheDuyetIndexViewModel { Tab = tab, TenDonVi = _user.TenDonVi, Cap = cap, DuocDuyet = duocDuyet, DaDuyet = da, TenTaiKhoan = canBo, NguoiKy = nguoiKy };
        }
        var trangThai = HienThi.ChoCap(cap.Value);
        var cho = (await _truyVan.TrongPhamViAsync()).Where(i => i.TrangThai == trangThai).OrderBy(i => i.DangKy.TgDi).ToList();
        return new PheDuyetIndexViewModel { Tab = tab, TenDonVi = _user.TenDonVi, Cap = cap, DuocDuyet = duocDuyet, ChoDuyet = await KemDeXuatAsync(cho), TenTaiKhoan = canBo, NguoiKy = nguoiKy };
    }

    public async Task<KetQua> QuyetDinhAsync(QuyetDinhViewModel vm, CapDonVi capYeuCau)
    {
        if (_user.CapDuyet != capYeuCau || _user.MaNd == 0)
        {
            return KetQua.Fail("Tài khoản không có thẩm quyền ra quyết định ở cấp này.");
        }
        var ids = vm.MaDk.Distinct().ToList();
        if (ids.Count == 0)
        {
            return KetQua.Fail("Chưa chọn đăng ký nào.");
        }
        if (!vm.DongY && string.IsNullOrWhiteSpace(vm.LyDo))
        {
            return KetQua.Fail("Phải nhập lý do khi không duyệt.");
        }
        if (string.IsNullOrWhiteSpace(vm.NguoiKy))
        {
            return KetQua.Fail("Phải nhập họ tên chỉ huy ký quyết định.");
        }
        var trangThaiCho = HienThi.ChoCap(capYeuCau);
        var list = (await _truyVan.TrongPhamViAsync(d => ids.Contains(d.MaDk))).Where(i => i.TrangThai == trangThaiCho).ToList();
        if (list.Count == 0)
        {
            return KetQua.Fail("Các đơn đã chọn không còn ở trạng thái chờ cấp này xét duyệt.");
        }
        if (vm.DongY && capYeuCau == CapDonVi.DaiDoi && !vm.BoQuaDeXuat)
        {
            var khongDeNghi = new List<string>();
            foreach (var i in list)
            {
                var dx = await _quyTac.DeXuatAsync(i.DangKy);
                if (dx.Muc == MucDeXuat.KhongDeNghi)
                {
                    khongDeNghi.Add($"{i.HocVien.HoTen}: {string.Join("; ", dx.CanCu)}");
                }
            }
            if (khongDeNghi.Count > 0)
            {
                return KetQua.XacNhan(khongDeNghi);
            }
        }

        var nguoiKy = vm.NguoiKy!.Trim();
        var daGhiCongVan = new HashSet<string>();
        var soDon = 0;
        foreach (var i in list)
        {
            var dk = i.DangKy;
            var (bang, khoa) = dk.BanGhiDuyet;
            // Thi ngoại ngữ: Học viện duyệt cả công văn một lần, mọi học viên trong công văn cùng kết quả.
            if (dk.LoaiDon == LoaiDon.ThiNgoaiNgu && !daGhiCongVan.Add(khoa))
            {
                soDon++;
                continue;
            }
            var moi = vm.DongY
                ? (capYeuCau < i.Loai.CapDuyet ? HienThi.ChoDuyetCap(capYeuCau + 1) : TrangThaiDuyet.DaDuyet)
                : TrangThaiDuyet.KhongDuyet;
            await _truyVan.GhiDuyetAsync(dk, capYeuCau, nguoiKy, moi);
            _nhatKy.Ghi(vm.DongY ? "Duyệt" : "Không duyệt", bang, khoa, new { trangthai_duyet = (int)dk.TrangThaiDuyet },
                new { cap = (int)capYeuCau, nguoi_ky = nguoiKy, trangthai_duyet = (int)moi }, vm.DongY ? null : vm.LyDo);
            soDon++;
        }
        await _db.SaveChangesAsync();
        var boQua = ids.Count - list.Count;
        return KetQua.Ok($"Đã ghi quyết định {(vm.DongY ? "đồng ý" : "không duyệt")} cho {soDon} đơn." + (boQua > 0 ? $" Bỏ qua {boQua} đơn không còn chờ duyệt." : string.Empty));
    }

    public async Task<BanInDanhSachViewModel> BanInDaiDoiAsync(DateOnly ngayDi)
    {
        var vm = await TrangDaiDoiAsync("ds", ngayDi);
        var hvIds = vm.DanhSachNgay.Select(i => i.HocVien.MaHv).ToList();
        return new BanInDanhSachViewModel
        {
            DonViBenTrai = (await _phamVi.CayAsync()).TenTieuDoan(_user.MaDonVi).ToUpperInvariant(),
            TenDonVi = _user.TenDonVi,
            TieuDe = "DANH SÁCH ĐỀ NGHỊ RA NGOÀI DOANH TRẠI",
            PhuDe = "Ngày " + ngayDi.ToString("dd/MM/yyyy"),
            LoaiBan = "daidoi",
            Muc = vm.DanhSachNgay,
            TenLop = vm.TenLop,
            ChucVu = await _db.HocViens.Where(h => hvIds.Contains(h.MaHv)).Select(h => new { h.MaHv, Ten = h.ChucVu!.TenChucVu }).ToDictionaryAsync(x => x.MaHv, x => x.Ten),
            NguoiKy = await NguoiKyGanNhatAsync(),
            NgayIn = _truyVan.Now
        };
    }
}
