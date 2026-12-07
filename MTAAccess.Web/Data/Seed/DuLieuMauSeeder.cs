using MTAAccess.Web.Extensions;
using Microsoft.AspNetCore.Identity;
using MTAAccess.Web.Authorization;
using System.Text.Json;
using MTAAccess.Web.Helpers;
using MTAAccess.Web.Services.Implementations;

namespace MTAAccess.Web.Data.Seed;

/// <summary>
/// Tạo bộ dữ liệu giả lập (không phải dữ liệu thật): 4 tiểu đoàn theo khối ngành, 15 đại đội, 49 lớp, khoảng 1.300 học viên, mỗi đơn vị một tài khoản dùng chung,
/// tủ vé đúng định mức, lịch sử ra vào 5 tuần trước và tình huống của tuần hiện tại. Thời gian tính tương đối theo thời điểm tạo.
/// Họ tên được ghép ngẫu nhiên từ danh sách họ, đệm, tên phổ biến; trùng tên người thật (nếu có) là ngẫu nhiên.
/// </summary>
public sealed class DuLieuMauSeeder
{
    private readonly ApplicationDbContext _db;
    private readonly IPasswordHasher<NguoiDung> _hasher;
    private readonly QuyDinh _quyDinh;
    private long _seed = 20261;

    /// <summary>Số tuần lịch sử ra vào giả lập trước tuần hiện tại.</summary>
    private const int SoTuanLichSu = 5;

    /// <summary>Tiểu đoàn quản lý học viên theo khối ngành.</summary>
    public static readonly (string Ma, string Ten)[] KhoiNganh =
    [
        ("D1", "Tiểu đoàn 1"), ("D2", "Tiểu đoàn 2"), ("D3", "Tiểu đoàn 3"), ("D4", "Tiểu đoàn 4")
    ];

    /// <summary>
    /// Đại đội giả lập: số đầu là khối (1 công nghệ thông tin, 2 vũ khí - đạn, 3 cơ điện tử, 4 cầu đường - công trình), hai số sau là khóa.
    /// Lớp đặt theo ngành + khóa (CNTTA59). Đại đội CLC (chất lượng cao) thuộc khối công nghệ thông tin, khóa 60.
    /// </summary>
    public static readonly DaiDoiMau[] CacDaiDoi =
    [
        new("C158", "Đại đội 158", "D1", 1, "58", 1, ["CNTTA", "CNTTB", "CNTTC", "CNTTD"]),
        new("C159", "Đại đội 159", "D1", 1, "59", 1, ["CNTTA", "CNTTB", "CNTTC", "CNTTD"]),
        new("C160", "Đại đội 160", "D1", 1, "60", 1, ["CNTTA", "CNTTB", "CNTTC", "CNTTD"]),
        new("C161", "Đại đội 161", "D1", 1, "61", 1, ["CNTTA", "CNTTB", "CNTTC", "CNTTD"]),
        new("CCLC", "Đại đội CLC", "D1", 1, "60", 5, ["CLCA", "CLCB", "CLCC"]),
        new("C258", "Đại đội 258", "D2", 2, "58", 1, ["VKA", "VKB", "DDA"]),
        new("C259", "Đại đội 259", "D2", 2, "59", 1, ["VKA", "VKB", "DDA"]),
        new("C260", "Đại đội 260", "D2", 2, "60", 1, ["VKA", "VKB", "DDA"]),
        new("C358", "Đại đội 358", "D3", 3, "58", 1, ["CDTA", "CDTB", "CDTC"]),
        new("C359", "Đại đội 359", "D3", 3, "59", 1, ["CDTA", "CDTB", "CDTC"]),
        new("C360", "Đại đội 360", "D3", 3, "60", 1, ["CDTA", "CDTB", "CDTC"]),
        new("C361", "Đại đội 361", "D3", 3, "61", 1, ["CDTA", "CDTB", "CDTC"]),
        new("C458", "Đại đội 458", "D4", 4, "58", 1, ["CDA", "CDB", "XDCTA"]),
        new("C459", "Đại đội 459", "D4", 4, "59", 1, ["CDA", "CDB", "XDCTA"]),
        new("C460", "Đại đội 460", "D4", 4, "60", 1, ["CDA", "CDB", "XDCTA"])
    ];

    /// <summary>Một đại đội mẫu: mã, tên, tiểu đoàn, khối, khóa, số thứ tự lớp đầu tiên trong khối (dùng ghép mã học viên), tiền tố lớp.</summary>
    public sealed record DaiDoiMau(string Ma, string Ten, string TieuDoan, int Khoi, string Khoa, int SttLopDau, string[] Lop);

    public DuLieuMauSeeder(ApplicationDbContext db, IPasswordHasher<NguoiDung> hasher, QuyDinh quyDinh)
    {
        _db = db;
        _hasher = hasher;
        _quyDinh = quyDinh;
    }

    private double Rnd()
    {
        _seed = (_seed * 1103515245 + 12345) & 0x7fffffff;
        return _seed / (double)0x7fffffff;
    }

    private T Pick<T>(IReadOnlyList<T> a) => a[(int)Math.Floor(Rnd() * a.Count)];

    private static DateTime AtTime(DateTime d, int h, int m = 0) => d.Date.AddHours(h).AddMinutes(m);

    /// <summary>Ghi toàn bộ dữ liệu mẫu vào cơ sở dữ liệu đang rỗng.</summary>
    /// <param name="now">Thời điểm hiện tại (giờ địa phương), làm mốc cho lịch sử giả lập.</param>
    /// <param name="matKhauMau">Mật khẩu chung của các tài khoản mẫu, đọc từ cấu hình.</param>
    public async Task TaoAsync(DateTime now, string matKhauMau, CancellationToken ct = default)
    {
        now = ThoiGian.CatGiay(now);
        _seed = 20261;

        // Cơ cấu giả lập: mỗi khối ngành một tiểu đoàn; đại đội đặt theo khóa (C159 = khối 1, khóa 59); lớp đặt theo ngành + khóa (CNTTA59).
        // Năm nhập học của từng đại đội khai báo ở appsettings.json (QuyDinh:NamNhapHoc); tỷ lệ vé theo năm học (QuyDinh:TyLeVe).
        var donVi = new List<DonVi>
        {
            new() { MaDv = "HV", TenDv = "Học viện Kỹ thuật quân sự", CapDv = CapDonVi.HocVien },
            new() { MaDv = "VB", TenDv = "Tổ vệ binh cổng", CapDv = CapDonVi.CoQuan, MaDvCha = "HV" }
        };
        foreach (var (ma, tenD) in KhoiNganh)
        {
            donVi.Add(new DonVi { MaDv = ma, TenDv = tenD, CapDv = CapDonVi.TieuDoan, MaDvCha = "HV" });
        }
        foreach (var dd in CacDaiDoi)
        {
            donVi.Add(new DonVi { MaDv = dd.Ma, TenDv = dd.Ten, CapDv = CapDonVi.DaiDoi, MaDvCha = dd.TieuDoan });
            foreach (var lop in dd.Lop)
            {
                donVi.Add(new DonVi { MaDv = lop + dd.Khoa, TenDv = "Lớp " + lop + dd.Khoa, CapDv = CapDonVi.Lop, MaDvCha = dd.Ma });
            }
        }
        var dvTheoMa = donVi.ToDictionary(d => d.MaDv);
        var capBac = new[] { "Binh nhất", "Hạ sĩ", "Trung sĩ", "Thượng sĩ", "Thiếu úy", "Trung úy", "Thượng úy", "Đại úy", "Thiếu tá", "Trung tá", "Thượng tá" }
            .Select((t, i) => new CapBac { MaCapBac = (byte)(i + 1), TenCapBac = t }).ToList();
        var chucVu = new[] { "Học viên", "Lớp trưởng", "Lớp phó", "Tiểu đội trưởng" }
            .Select((t, i) => new ChucVu { MaChucVu = (byte)(i + 1), TenChucVu = t }).ToList();

        // Năm học thứ mấy của đại đội tại thời điểm tạo (lên năm vào tháng QuyDinh:ThangLenNam) và tỷ lệ vé tương ứng.
        byte NamThu(string maDd) => _quyDinh.NamNhapHoc.TryGetValue(maDd, out var nam)
            ? (byte)Math.Clamp(now.Year - nam + (now.Month >= _quyDinh.ThangLenNam ? 1 : 0), 0, 5) : (byte)0;

        // Học viên: mỗi lớp 24–30 người, họ tên ghép ngẫu nhiên. Mã = khóa (2 số) + khối + số thứ tự lớp trong khối + số thứ tự (2 số), ví dụ 591205.
        string[] ho = ["Nguyễn", "Nguyễn", "Nguyễn", "Trần", "Trần", "Lê", "Lê", "Phạm", "Hoàng", "Huỳnh", "Vũ", "Võ", "Đặng", "Bùi", "Đỗ", "Hồ", "Ngô", "Dương", "Lý", "Đinh", "Trịnh", "Phan", "Mai", "Tạ", "Lương", "Cao", "Hà", "Chu", "Lò", "Nông"];
        string[] dem = ["Văn", "Văn", "Đức", "Minh", "Quang", "Hữu", "Thành", "Tiến", "Hoàng", "Ngọc", "Xuân", "Công", "Duy", "Trọng", "Mạnh", "Anh", "Bá", "Đình", "Gia", "Hải", "Khắc", "Như", "Thế", "Trung", "Việt"];
        string[] ten = ["An", "Anh", "Bảo", "Bình", "Cường", "Chiến", "Dũng", "Duy", "Đạt", "Đức", "Giang", "Hải", "Hiếu", "Hiệp", "Hoàng", "Hùng", "Huy", "Hưng", "Khánh", "Khoa", "Kiên", "Lâm", "Linh", "Long", "Lộc", "Mạnh", "Minh", "Nam", "Nghĩa", "Nhật", "Phong", "Phúc", "Quân", "Quang", "Sơn", "Tâm", "Tài", "Thái", "Thắng", "Thành", "Thịnh", "Toàn", "Trung", "Tú", "Tuấn", "Tùng", "Việt", "Vinh", "Vũ", "Hà"];
        string[] xa = ["Thư Lâm", "Tiên Lãng", "Yên Phong", "Văn Lâm", "Kim Sơn", "Hoằng Hóa", "Diễn Châu", "Cẩm Xuyên", "Hải Lăng", "Phú Vang", "Hòa Vang", "Bình Sơn", "Cam Lâm", "Củ Chi", "Phong Điền"];
        var tinh = TinhThanhService.DuPhong;
        var tinhBac = tinh.Where(t => t.KhuVuc == KhuVuc.MienBac).ToList();
        var tinhNam = tinh.Where(t => t.KhuVuc == KhuVuc.MienNam).ToList();
        var hocVien = new List<HocVien>();
        foreach (var dd in CacDaiDoi)
        {
            var nam = NamThu(dd.Ma);
            for (var k = 0; k < dd.Lop.Length; k++)
            {
                var maLop = dd.Lop[k] + dd.Khoa;
                var goc = dd.Khoa + dd.Khoi.ToString() + (dd.SttLopDau + k).ToString();
                var siSo = 24 + (int)Math.Floor(Rnd() * 7);
                for (var i = 1; i <= siSo; i++)
                {
                    // Cấp bậc theo năm học: năm 2 binh nhất/hạ sĩ, năm 3 hạ sĩ/trung sĩ, năm 4 trung sĩ/thượng sĩ, năm 5 thượng sĩ.
                    var cb = Math.Clamp(nam - 1 + (Rnd() < .5 ? 0 : 1) + (i == 1 ? 1 : 0), 1, 4);
                    hocVien.Add(new HocVien
                    {
                        MaHv = goc + i.ToString("00"),
                        HoTen = $"{Pick(ho)} {Pick(dem)} {Pick(ten)}",
                        MaCapBac = (byte)cb,
                        MaChucVu = (byte)(i == 1 ? 2 : i == 2 ? 3 : i is 3 or 4 or 5 ? 4 : 1),
                        MaLop = maLop
                    });
                }
            }
        }
        var hvTheoMa = hocVien.ToDictionary(h => h.MaHv);
        var hvTheoLop = hocVien.GroupBy(h => h.MaLop).ToDictionary(g => g.Key, g => g.ToList());
        HocVien HV(string ma) => hvTheoMa[ma];
        // Địa chỉ tranh thủ: "Tỉnh, chi tiết" (TRANHTHU.diadiem_tt). Miền Bắc / Nam suy ra từ tỉnh đứng đầu.
        string DiaChi(bool mienNam) => $"{Pick(mienNam ? tinhNam : tinhBac).TenTinh}, thôn {1 + (int)Math.Floor(Rnd() * 9)}, xã {Pick(xa)}";

        var nhom = new (NhomQuyenMa Ma, string Ten, string MoTa)[]
        {
            (NhomQuyenMa.QuanTri, "Quản trị hệ thống", "Quản trị người dùng, danh mục, nhật ký, sao lưu"),
            (NhomQuyenMa.Lop, "Lớp", "Tài khoản của lớp: lập danh sách đề nghị ra ngoài"),
            (NhomQuyenMa.DaiDoi, "Đại đội", "Xét duyệt cấp đại đội, phát vé, xác nhận có mặt"),
            (NhomQuyenMa.TieuDoan, "Tiểu đoàn", "Tổng hợp, lập công văn thi ngoại ngữ, phê duyệt cấp tiểu đoàn"),
            (NhomQuyenMa.HocVien, "Học viện", "Phê duyệt cấp Học viện"),
            (NhomQuyenMa.VeBinh, "Vệ binh", "Soát vé, ghi lượt ra vào tại cổng")
        }.Select(n => new NhomQuyen { MaNhom = (byte)n.Ma, TenNhom = n.Ten, MoTa = n.MoTa }).ToList();
        var quyen = DanhSachQuyen().ToList();
        var phanQuyen = PhanQuyenMacDinh().ToList();

        // Mỗi đơn vị một tài khoản dùng chung.
        var nguoiDung = new List<NguoiDung>();
        NguoiDung Tk(string tenDn, NhomQuyenMa n, string maDv, string tenNd)
        {
            var t = new NguoiDung
            {
                UserName = tenDn, NormalizedUserName = tenDn.ToUpperInvariant(), NhomQuyen = (byte)n, MaDv = maDv, TenNd = tenNd, TinhTrang = 1, LockoutEnabled = true
            };
            t.PasswordHash = string.IsNullOrEmpty(matKhauMau) ? null : _hasher.HashPassword(t, matKhauMau);
            nguoiDung.Add(t);
            return t;
        }
        Tk("admin", NhomQuyenMa.QuanTri, "HV", "Quản trị hệ thống");
        var tkHv = Tk("vanphong", NhomQuyenMa.HocVien, "HV", "Văn phòng Học viện");
        var tkVb = Tk("vebinh", NhomQuyenMa.VeBinh, "VB", "Tổ vệ binh cổng");
        var tkD = new Dictionary<string, NguoiDung>();
        var tkDd = new Dictionary<string, NguoiDung>();
        var tkLop = new Dictionary<string, NguoiDung>();
        var nguoiKy = new Dictionary<NguoiDung, string> { [tkHv] = "Thượng tá Vũ Đình Tuấn" };
        foreach (var (ma, tenD) in KhoiNganh)
        {
            tkD[ma] = Tk(ma.ToLowerInvariant(), NhomQuyenMa.TieuDoan, ma, "Trực ban " + tenD);
            nguoiKy[tkD[ma]] = $"{(Rnd() < .5 ? "Trung tá" : "Thiếu tá")} {Pick(ho)} {Pick(dem)} {Pick(ten)}";
        }
        foreach (var dd in CacDaiDoi)
        {
            tkDd[dd.Ma] = Tk(dd.Ma.ToLowerInvariant(), NhomQuyenMa.DaiDoi, dd.Ma, "Trực ban " + dd.Ten);
            nguoiKy[tkDd[dd.Ma]] = $"{(Rnd() < .6 ? "Đại úy" : "Thượng úy")} {Pick(ho)} {Pick(dem)} {Pick(ten)}";
            foreach (var lop in dd.Lop)
            {
                var maLop = lop + dd.Khoa;
                tkLop[maLop] = Tk("lt." + maLop.ToLowerInvariant(), NhomQuyenMa.Lop, maLop, "Lớp " + maLop);
            }
        }

        // Tủ vé của mỗi đại đội: đúng định mức = FLOOR(quân số × tỷ lệ của năm học hiện tại).
        var giay = new List<GiayRaVao>();
        string DaiDoiCua(string maHv) => dvTheoMa[HV(maHv).MaLop].MaDvCha!;
        string TieuDoanCua(string maHv) => dvTheoMa[DaiDoiCua(maHv)].MaDvCha!;
        var quanSoDd = hocVien.GroupBy(DaiDoiCuaHv).ToDictionary(g => g.Key, g => g.Count());
        string DaiDoiCuaHv(HocVien h) => dvTheoMa[h.MaLop].MaDvCha!;
        foreach (var dd in CacDaiDoi)
        {
            var dinhMuc = (int)Math.Floor(quanSoDd[dd.Ma] * _quyDinh.TyLeCua(NamThu(dd.Ma)) / 100m);
            for (var i = 1; i <= dinhMuc; i++)
            {
                giay.Add(new GiayRaVao { SoGiay = $"{dd.Ma[1..]}-{i:000}", LoaiGiay = LoaiGiay.VeRaVao, MaDv = dd.Ma, TrangThai = TrangThaiGiay.TrongKho, TrangThaiTichKe = TrangThaiTichKe.Con });
            }
        }
        var giayTheoDd = giay.GroupBy(g => g.MaDv).ToDictionary(g => g.Key, g => g.ToList());

        var raNgoai = new List<RaNgoai>();
        var tranhThu = new List<TranhThu>();
        var congVan = new List<ThiNgoaiNgu>();
        var capPhat = new List<CapPhatGiay>();
        var luot = new List<LuotRaVao>();
        var viPham = new List<ViPham>();
        // Nhật ký được ghi sau khi các bảng có khóa (ma_rangoai, Id người dùng) nên giữ dạng hàm tính khóa.
        var nhatKy = new List<(DateTime Tg, NguoiDung Nd, string HanhDong, string Bang, Func<string> Khoa, object? Cu, object? Moi, string? LyDo)>();
        var lyDo = new Dictionary<string, string[]>
        {
            [MaLoaiRaNgoai.NgayNghi] = ["Mua đồ dùng cá nhân", "Thăm người thân", "Đi sửa máy tính", "Gặp gia đình lên thăm", "Mua tài liệu học tập"],
            [MaLoaiRaNgoai.GioNghi] = ["Mua thuốc", "Đi ngân hàng", "Sửa điện thoại"],
            [MaLoaiRaNgoai.TranhThuBac] = ["Về thăm gia đình", "Gia đình có việc riêng"],
            [MaLoaiRaNgoai.TranhThuNam] = ["Về thăm gia đình"]
        };
        string[] noiDen = ["Cầu Giấy, Hà Nội", "Bắc Từ Liêm, Hà Nội", "Đống Đa, Hà Nội", "Hoàn Kiếm, Hà Nội", "Hà Đông, Hà Nội", "Thanh Xuân, Hà Nội"];

        var soNp = new Dictionary<string, int>();
        Don NewDk(string maHv, string maLoai, DateTime ngayLap, DateTime di, DateTime ve, string? noi = null, bool gui = true)
        {
            var h = HV(maHv);
            var lop = tkLop[h.MaLop];
            di = ThoiGian.CatGiay(di);
            ve = ThoiGian.CatGiay(ve);
            ngayLap = ThoiGian.CatGiay(ngayLap);
            var don = new Don(maHv, maLoai, di, ve);
            if (MaLoaiRaNgoai.LaTranhThu(maLoai))
            {
                var tienTo = $"NP{ngayLap:yy}-{DaiDoiCua(maHv)[1..]}-";
                soNp[tienTo] = soNp.GetValueOrDefault(tienTo) + 1;
                don.T = new TranhThu
                {
                    SoGiayNp = tienTo + soNp[tienTo].ToString("0000"), MaHv = maHv, NgayLap = ngayLap, TgNghi = di, TgTraPhep = ve,
                    DiaDiem = noi ?? DiaChi(maLoai == MaLoaiRaNgoai.TranhThuNam), LyDo = Pick(lyDo[maLoai]), NguoiDung = lop, TenNd = lop.TenNd
                };
                tranhThu.Add(don.T);
            }
            else
            {
                don.R = new RaNgoai
                {
                    MaHv = maHv, LoaiRaNgoai = maLoai == MaLoaiRaNgoai.GioNghi ? LoaiRaNgoaiMa.GioNghi : LoaiRaNgoaiMa.NgayNghi, NgayDk = ngayLap,
                    TgRa = di, TgVao = ve, DiaDiem = noi ?? Pick(noiDen), LyDo = Pick(lyDo[maLoai]), NguoiDung = lop, TenNd = lop.TenNd
                };
                raNgoai.Add(don.R);
            }
            var (bang, khoa) = don.BanGhi;
            nhatKy.Add((ngayLap, lop, "Thêm", bang, khoa, null, new { ma_hv = maHv, loai = maLoai, thoigian_di = di, thoigian_ve = ve }, null));
            if (gui)
            {
                don.TrangThai = TrangThaiDuyet.ChoDaiDoi;
                nhatKy.Add((ngayLap.AddMinutes(30), lop, "Gửi đại đội", bang, khoa, new { trangthai_duyet = 0 }, new { trangthai_duyet = 1 }, null));
            }
            return don;
        }
        NguoiDung TkDuyet(string maHv, CapDonVi cap) => cap == CapDonVi.DaiDoi ? tkDd[DaiDoiCua(maHv)] : cap == CapDonVi.TieuDoan ? tkD[TieuDoanCua(maHv)] : tkHv;
        void Approve(Don d, CapDonVi cap, bool ok, DateTime tg, string? reason = null)
        {
            var tk = TkDuyet(d.MaHv, cap);
            var ky = nguoiKy[tk];
            var capDuyet = LoaiRaNgoai.Lay(d.MaLoai).CapDuyet;
            var cu = d.TrangThai;
            var moi = ok ? (cap < capDuyet ? HienThi.ChoDuyetCap(cap + 1) : TrangThaiDuyet.DaDuyet) : TrangThaiDuyet.KhongDuyet;
            if (d.R != null)
            {
                if (cap == CapDonVi.DaiDoi) d.R.ChC = ky; else d.R.ChTieuDoan = ky;
            }
            else if (d.T != null)
            {
                switch (cap)
                {
                    case CapDonVi.DaiDoi: d.T.ChPheDuyet = ky; break;
                    case CapDonVi.TieuDoan: d.T.ChD = ky; break;
                    default: d.T.ThuTruongHv = ky; break;
                }
            }
            d.TrangThai = moi;
            var (bang, khoa) = d.BanGhi;
            nhatKy.Add((ThoiGian.CatGiay(tg), tk, ok ? "Duyệt" : "Không duyệt", bang, khoa, new { trangthai_duyet = (int)cu },
                new { cap = (int)cap, nguoi_ky = ky, trangthai_duyet = (int)moi }, ok ? null : reason ?? "Chưa hoàn thành nhiệm vụ trong tuần"));
        }

        // Thi ngoại ngữ: tiểu đoàn lập công văn kèm danh sách (CT_THINGOAINGU), trình Học viện; Học viện duyệt cả công văn.
        var soCv = new Dictionary<string, int>();
        (ThiNgoaiNgu Cv, List<Don> Dons) LapCongVan(IReadOnlyList<string> maHvs, DateTime ngay, DateTime di, DateTime ve, bool hocVienDuyet, DateTime? tgDuyet = null)
        {
            ngay = ThoiGian.CatGiay(ngay);
            var maD = TieuDoanCua(maHvs[0]);
            var tk = tkD[maD];
            soCv[maD] = soCv.GetValueOrDefault(maD) + 1;
            var cv = new ThiNgoaiNgu
            {
                SoCongVan = $"{soCv[maD]:00}/CV-{maD}", NgayQd = DateOnly.FromDateTime(ngay), MaDvDeNghi = maD, ChiHuyD = nguoiKy[tk],
                TrangThaiDuyet = TrangThaiDuyet.ChoHocVien, NguoiDung = tk, TenNd = tk.TenNd
            };
            var dons = new List<Don>();
            foreach (var ma in maHvs)
            {
                var ct = new CtThiNgoaiNgu
                {
                    SoCongVan = cv.SoCongVan, MaHv = ma, TgDi = ThoiGian.CatGiay(di), TgVe = ThoiGian.CatGiay(ve), DiaDiem = "Trường Đại học Ngoại ngữ, Cầu Giấy, Hà Nội"
                };
                cv.ChiTiets.Add(ct);
                dons.Add(new Don(ma, MaLoaiRaNgoai.NgoaiNgu, ct.TgDi, ct.TgVe) { N = ct });
            }
            congVan.Add(cv);
            var so = cv.SoCongVan;
            nhatKy.Add((ngay, tk, "Lập công văn", "THINGOAINGU", () => so, null,
                new { so_congvan = so, ngay_qd = cv.NgayQd, donvi_denghi = maD, nguoi_ky = cv.ChiHuyD, trangthai_duyet = (int)cv.TrangThaiDuyet, hoc_vien = maHvs }, null));
            if (hocVienDuyet)
            {
                cv.ThuTruongHocVien = nguoiKy[tkHv];
                cv.TrangThaiDuyet = TrangThaiDuyet.DaDuyet;
                nhatKy.Add((ThoiGian.CatGiay(tgDuyet ?? ngay.AddDays(1)), tkHv, "Duyệt", "THINGOAINGU", () => so, new { trangthai_duyet = (int)TrangThaiDuyet.ChoHocVien },
                    new { cap = (int)CapDonVi.HocVien, nguoi_ky = cv.ThuTruongHocVien, trangthai_duyet = (int)TrangThaiDuyet.DaDuyet }, null));
            }
            return (cv, dons);
        }
        CapPhatGiay? PhatVe(Don d, DateTime tg)
        {
            var dd = DaiDoiCua(d.MaHv);
            var free = giayTheoDd[dd].Where(x => x.TrangThai == TrangThaiGiay.TrongKho).ToList();
            if (free.Count == 0)
            {
                return null;
            }
            var g = free[(int)Math.Floor(Rnd() * free.Count)];
            g.TrangThai = TrangThaiGiay.DangCap;
            var cg = new CapPhatGiay { GiayRaVao = g, SoGiay = g.SoGiay, RaNgoai = d.R, TranhThu = d.T, NguoiCap = tkDd[dd].TenNd, TgCap = ThoiGian.CatGiay(tg) };
            capPhat.Add(cg);
            d.Cap = cg;
            return cg;
        }
        LuotRaVao Luot(Don d, HuongRaVao huong, DateTime tg, NguoiDung? ghi = null, int? phutMuon = null)
        {
            var l = new LuotRaVao
            {
                CapPhat = d.Cap, CtThiNgoaiNgu = d.Cap == null ? d.N : null, MaHv = d.MaHv, Huong = huong, TgGhi = ThoiGian.CatGiay(tg),
                NguoiGhi = (ghi ?? tkVb).TenNd, SoPhutMuon = phutMuon
            };
            luot.Add(l);
            var g = d.Cap?.GiayRaVao;
            if (g != null && huong != HuongRaVao.CoMat)
            {
                g.TrangThaiTichKe = huong == HuongRaVao.Ra ? TrangThaiTichKe.DangGiuOCong : TrangThaiTichKe.Con;
            }
            return l;
        }
        void ThuVe(Don d, DateTime tg)
        {
            if (d.Cap != null)
            {
                d.Cap.TgThu = ThoiGian.CatGiay(tg);
                d.Cap.GiayRaVao!.TrangThai = TrangThaiGiay.TrongKho;
                d.Cap.GiayRaVao.TrangThaiTichKe = TrangThaiTichKe.Con;
            }
        }
        ViPham VP(string maHv, string tenVp, DateTime tg, LuotRaVao? l = null, NguoiDung? ghi = null)
        {
            var nd = ghi ?? tkVb;
            var v = new ViPham
            {
                MaHv = maHv, TenViPham = tenVp, MucDo = GoiYViPham.MucDoCua(tenVp), LuotRaVao = l, Tg = ThoiGian.CatGiay(tg), NguoiDung = nd, TenNd = nd.TenNd
            };
            viPham.Add(v);
            return v;
        }
        // Đại đội xác nhận có mặt: lượt có mặt (huongdi = 3) kèm số phút muộn, thu vé về tủ; muộn thì tự ghi vi phạm gắn với lượt đó.
        void CoMat(Don d, DateTime tg)
        {
            tg = ThoiGian.CatGiay(tg);
            var tk = tkDd[DaiDoiCua(d.MaHv)];
            var phut = tg > d.Ve ? (int)(tg - d.Ve).TotalMinutes : 0;
            var l = Luot(d, HuongRaVao.CoMat, tg, tk, phut);
            ThuVe(d, tg);
            if (phut > 0)
            {
                VP(d.MaHv, TenViPham.VeMuon, tg, l, tk);
            }
        }

        var thisMon = ThoiGian.DauTuan(now);
        var lops = donVi.Where(x => x.CapDv == CapDonVi.Lop).Select(x => x.MaDv).ToList();
        List<HocVien> HvLop(string l) => hvTheoLop[l];
        // Các đơn vị dùng cho tình huống minh họa (tương ứng tài khoản trong README): lớp CNTTB59 đã gửi chờ Đại đội 159,
        // lớp CNTTA59 đang lập nháp, lớp CNTTA58 đang chờ cấp trên, lớp CNTTB58 có học viên ra ngoài hôm nay.
        const string hvXau = "591205"; // học viên vi phạm lặp lại (lớp CNTTB59), minh họa đề xuất "Không đề nghị"

        // Lịch sử 5 tuần trước: mỗi lớp gửi 2–5 đơn mỗi tuần (trong chỉ tiêu ngày của lớp), đi hết quy trình.
        for (var w = SoTuanLichSu; w >= 1; w--)
        {
            var mon = thisMon.AddDays(-7 * w);
            var tue = mon.AddDays(1);
            var fri = mon.AddDays(4);
            var sat = mon.AddDays(5);
            var sun = mon.AddDays(6);
            var daDung = new HashSet<string>();
            foreach (var l in lops)
            {
                var pool = HvLop(l).Where(h => h.MaHv != hvXau).OrderBy(_ => Rnd()).ToList();
                var n = 2 + (int)Math.Floor(Rnd() * 4);
                var list = pool.Take(n).ToList();
                if (l == "CNTTB59" && (w == 1 || w == 3))
                {
                    list = list.Take(3).Append(HV(hvXau)).ToList();
                }
                for (var k = 0; k < list.Count; k++)
                {
                    var h = list[k];
                    daDung.Add(h.MaHv);
                    var maLoai = MaLoaiRaNgoai.NgayNghi;
                    var di = AtTime(Rnd() < .5 ? sat : sun, 7, 30);
                    var ve = AtTime(di, 20, 30);
                    if (k == 0 && h.MaHv != hvXau && Rnd() < .5)
                    {
                        maLoai = Rnd() < .2 ? MaLoaiRaNgoai.TranhThuNam : MaLoaiRaNgoai.TranhThuBac;
                        di = AtTime(fri, 16, 30);
                        ve = AtTime(sun, 18);
                    }
                    else if (k == 1 && Rnd() < .3)
                    {
                        maLoai = MaLoaiRaNgoai.GioNghi;
                        di = AtTime(mon.AddDays(2), 17, 15);
                        ve = AtTime(di, 20, 45);
                    }
                    var dk = NewDk(h.MaHv, maLoai, AtTime(tue, 8), di, ve);
                    var capDuyet = LoaiRaNgoai.Lay(maLoai).CapDuyet;
                    var ok = h.MaHv == hvXau || Rnd() > .08;
                    Approve(dk, CapDonVi.DaiDoi, ok, AtTime(tue.AddDays(1), 9, 10));
                    if (!ok)
                    {
                        continue;
                    }
                    for (var c = 3; c <= (int)capDuyet; c++)
                    {
                        Approve(dk, (CapDonVi)c, true, AtTime(tue.AddDays(c - 1), 10));
                    }
                    if (PhatVe(dk, di.AddMinutes(-40)) == null)
                    {
                        continue;
                    }
                    if (Rnd() < .05 && h.MaHv != hvXau)
                    {
                        ThuVe(dk, AtTime(ve, 21, 30)); // nhận vé nhưng không ra, trả vé về tủ
                        continue;
                    }
                    Luot(dk, HuongRaVao.Ra, di.AddMinutes(Math.Floor(Rnd() * 40)));
                    var tre = Rnd() < .1 ? 10 + (int)Math.Floor(Rnd() * 50) : -(int)Math.Floor(10 + Rnd() * 60);
                    if (h.MaHv == hvXau)
                    {
                        tre = 25 + w * 5;
                    }
                    Luot(dk, HuongRaVao.Vao, ve.AddMinutes(tre - 8));
                    CoMat(dk, ve.AddMinutes(tre));
                }
            }
            // Tuần 4 và tuần 2: mỗi tiểu đoàn lập một công văn thi ngoại ngữ cho 2–3 học viên, Học viện duyệt; ra cổng bằng công văn, không dùng vé.
            if (w is 4 or 2)
            {
                foreach (var (maD, _) in KhoiNganh)
                {
                    var thi = hocVien.Where(h => h.MaHv != hvXau && !daDung.Contains(h.MaHv) && TieuDoanCua(h.MaHv) == maD)
                        .OrderBy(_ => Rnd()).Take(2 + (int)Math.Floor(Rnd() * 2)).Select(h => h.MaHv).ToList();
                    var ngayThi = mon.AddDays(3);
                    var (_, dons) = LapCongVan(thi, AtTime(tue, 15), AtTime(ngayThi, 6, 30), AtTime(ngayThi, 16, 30), true, AtTime(tue.AddDays(1), 10));
                    foreach (var d in dons)
                    {
                        Luot(d, HuongRaVao.Ra, AtTime(ngayThi, 6, 40));
                        Luot(d, HuongRaVao.Vao, AtTime(ngayThi, 16, 10));
                        CoMat(d, AtTime(ngayThi, 16, 25));
                    }
                }
            }
        }
        VP(hvXau, TenViPham.LeTiet, AtTime(now.AddDays(-9), 7, 40));

        // ----- Tuần hiện tại -----
        var nextSat = ThoiGian.DauTuan(now.AddDays(7)).AddDays(5);
        var nextFri = nextSat.AddDays(-1);
        var nextSun = nextSat.AddDays(1);

        // CNTTB59 đã gửi, chờ Đại đội 159 xét duyệt.
        var guiA = now.AddDays(-1);
        NewDk("591202", MaLoaiRaNgoai.NgayNghi, guiA, AtTime(nextSat, 7, 30), AtTime(nextSat, 20, 30));
        NewDk(hvXau, MaLoaiRaNgoai.NgayNghi, guiA, AtTime(nextSat, 7, 30), AtTime(nextSat, 20, 30));
        NewDk("591203", MaLoaiRaNgoai.NgayNghi, guiA, AtTime(nextSun, 8), AtTime(nextSun, 20));
        NewDk("591211", MaLoaiRaNgoai.TranhThuBac, guiA, AtTime(nextFri, 16, 30), AtTime(nextSun, 18), "Hà Nội, phường Phú Diễn");
        NewDk("591210", MaLoaiRaNgoai.TranhThuNam, guiA, AtTime(nextFri, 16, 30), AtTime(nextSun, 18), "Khánh Hòa, xã Cam Lâm");

        // CNTTA59 đang lập (nháp, chưa gửi).
        NewDk("591103", MaLoaiRaNgoai.NgayNghi, now, AtTime(nextSat, 7, 30), AtTime(nextSat, 20, 30), "Cầu Giấy, Hà Nội", gui: false);
        NewDk("591106", MaLoaiRaNgoai.NgayNghi, now, AtTime(nextSun, 8), AtTime(nextSun, 20), "Hà Đông, Hà Nội", gui: false);

        // CNTTA58: Đại đội 158 đã duyệt, chờ Tiểu đoàn 1 / Học viện; công văn thi ngoại ngữ chờ Học viện duyệt.
        var guiC = now.AddDays(-2);
        var c1 = HvLop("CNTTA58");
        Approve(NewDk(c1[3].MaHv, MaLoaiRaNgoai.TranhThuBac, guiC, AtTime(nextFri, 16, 30), AtTime(nextSun, 18)), CapDonVi.DaiDoi, true, now.AddDays(-1));
        Approve(NewDk(c1[5].MaHv, MaLoaiRaNgoai.TranhThuBac, guiC, AtTime(nextFri, 16, 30), AtTime(nextSun, 18)), CapDonVi.DaiDoi, true, now.AddDays(-1));
        var tn = NewDk(c1[7].MaHv, MaLoaiRaNgoai.TranhThuNam, guiC, AtTime(nextFri, 16, 30), AtTime(nextSun, 18));
        Approve(tn, CapDonVi.DaiDoi, true, now.AddDays(-1));
        Approve(tn, CapDonVi.TieuDoan, true, now.AddHours(-1));
        LapCongVan([c1[8].MaHv], now.AddHours(-2), AtTime(nextSat.AddDays(-3), 6, 30), AtTime(nextSat.AddDays(-3), 16, 30), false);
        Approve(NewDk(c1[9].MaHv, MaLoaiRaNgoai.NgayNghi, guiC, AtTime(nextSat, 7, 30), AtTime(nextSat, 20, 30)), CapDonVi.DaiDoi, false, now.AddDays(-1), "Chưa hoàn thành bài kiểm tra định kỳ");
        Approve(NewDk(c1[10].MaHv, MaLoaiRaNgoai.NgayNghi, guiC, AtTime(nextSat, 7, 30), AtTime(nextSat, 20, 30)), CapDonVi.DaiDoi, true, now.AddDays(-1));

        // Các lớp khác: một số đơn đã gửi chờ đại đội, để mỗi đại đội đều có việc cần xét duyệt.
        foreach (var l in lops.Where(l => l is not ("CNTTA58" or "CNTTB58" or "CNTTA59" or "CNTTB59")))
        {
            if (Rnd() < .5)
            {
                continue;
            }
            foreach (var h in HvLop(l).OrderBy(_ => Rnd()).Take(1 + (int)Math.Floor(Rnd() * 3)))
            {
                var ngay = Rnd() < .5 ? nextSat : nextSun;
                NewDk(h.MaHv, MaLoaiRaNgoai.NgayNghi, now.AddDays(-1), AtTime(ngay, 7, 30), AtTime(ngay, 20, 30));
            }
        }

        // CNTTB58: ra ngoài hôm nay: có người đang ở ngoài, người quá giờ, người chưa ra, người đã vào cổng chờ đại đội xác nhận có mặt.
        var kh = HvLop("CNTTB58");
        var loaiNay = now.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday ? MaLoaiRaNgoai.NgayNghi : MaLoaiRaNgoai.GioNghi;
        DateTime M(int phut) => now.AddMinutes(phut);
        var plan = new (HocVien H, int A, int B, string Kieu)[]
        {
            (kh[4], -150, 150, "ngoai"), (kh[6], -200, -45, "quagio"), (kh[8], -10, 240, "chua_ra"), (kh[11], -170, 60, "vao_chua_co_mat")
        };
        foreach (var (h, a, b, kieu) in plan)
        {
            var dk = NewDk(h.MaHv, loaiNay, now.AddDays(-3), M(a), M(b));
            Approve(dk, CapDonVi.DaiDoi, true, now.AddDays(-2));
            if (PhatVe(dk, M(a - 30)) == null || kieu == "chua_ra")
            {
                continue;
            }
            Luot(dk, HuongRaVao.Ra, M(a + 5));
            if (kieu == "vao_chua_co_mat")
            {
                Luot(dk, HuongRaVao.Vao, M(-5));
            }
        }

        _db.DonVis.AddRange(donVi);
        _db.CapBacs.AddRange(capBac);
        _db.ChucVus.AddRange(chucVu);
        _db.HocViens.AddRange(hocVien);
        _db.NhomQuyens.AddRange(nhom);
        _db.Quyens.AddRange(quyen);
        _db.PhanQuyens.AddRange(phanQuyen);
        _db.NguoiDungs.AddRange(nguoiDung);
        _db.GiayRaVaos.AddRange(giay);
        _db.RaNgoais.AddRange(raNgoai);
        _db.TranhThus.AddRange(tranhThu);
        _db.ThiNgoaiNgus.AddRange(congVan);
        _db.CapPhatGiays.AddRange(capPhat);
        _db.LuotRaVaos.AddRange(luot);
        _db.ViPhams.AddRange(viPham);
        await _db.SaveChangesAsync(ct);

        // Nhật ký hoạt động của các bước trên (thời điểm duyệt, người ký, lý do không duyệt đọc từ đây), theo thứ tự thời gian.
        foreach (var n in nhatKy.OrderBy(x => x.Tg))
        {
            _db.NhatKys.Add(new NhatKy
            {
                MaNd = n.Nd.Id, Tg = n.Tg, HanhDong = n.HanhDong, BangTacDong = n.Bang, KhoaBanGhi = n.Khoa(),
                GiaTriCu = n.Cu == null ? null : JsonSerializer.Serialize(n.Cu, NhatKyService.Json),
                GiaTriMoi = (n.Moi == null ? null : JsonSerializer.Serialize(n.Moi, NhatKyService.Json)) + (n.LyDo == null ? "" : NhatKyService.DauLyDo + n.LyDo)
            });
        }
        // Ghi một lần cho nhanh rồi tính chuỗi mã băm theo đúng thứ tự ma_nk (cùng công thức với lúc ghi thường).
        _db.GiuNguyenMaBam = true;
        try
        {
            await _db.SaveChangesAsync(ct);
            var truoc = Array.Empty<byte>();
            foreach (var d in await _db.NhatKys.OrderBy(x => x.MaNk).ToListAsync(ct))
            {
                d.MaBamNoiTiep = ApplicationDbContext.TinhMaBam(d, truoc);
                truoc = d.MaBamNoiTiep;
            }
            await _db.SaveChangesAsync(ct);
        }
        finally
        {
            _db.GiuNguyenMaBam = false;
        }
        _db.ChangeTracker.Clear();
    }

    /// <summary>Một đơn của dữ liệu mẫu: dòng RANGOAI, TRANHTHU hoặc CT_THINGOAINGU cùng lần cấp vé gần nhất.</summary>
    private sealed class Don(string maHv, string maLoai, DateTime di, DateTime ve)
    {
        public string MaHv { get; } = maHv;
        public string MaLoai { get; } = maLoai;
        public DateTime Di { get; } = di;
        public DateTime Ve { get; } = ve;
        public RaNgoai? R { get; set; }
        public TranhThu? T { get; set; }
        public CtThiNgoaiNgu? N { get; set; }
        public CapPhatGiay? Cap { get; set; }

        public TrangThaiDuyet TrangThai
        {
            get => R?.TrangThaiDuyet ?? T?.TrangThaiDuyet ?? N?.CongVan?.TrangThaiDuyet ?? TrangThaiDuyet.Nhap;
            set
            {
                if (R != null) R.TrangThaiDuyet = value;
                if (T != null) T.TrangThaiDuyet = value;
            }
        }

        public (string Bang, Func<string> Khoa) BanGhi
        {
            get
            {
                if (R != null)
                {
                    var r = R;
                    return ("RANGOAI", () => r.MaRaNgoai.ToString(System.Globalization.CultureInfo.InvariantCulture));
                }
                var t = T!;
                return ("TRANHTHU", () => t.SoGiayNp);
            }
        }
    }

    /// <summary>Danh mục quyền (QUYEN): mỗi mô đun hai quyền, "Mxx" xem và "MxxC" cập nhật, xử lý.</summary>
    public static IEnumerable<Quyen> DanhSachQuyen()
    {
        foreach (var m in DanhMucMoDun.TatCa.Where(m => m.Ma != MaMoDun.TrangLamViec))
        {
            yield return new Quyen { MaQuyen = Quyen.MaXem(m.Ma), TenQuyen = "Xem " + m.TenMenu.ToLowerInvariant(), MoTa = m.TieuDe };
            yield return new Quyen { MaQuyen = Quyen.MaCapNhat(m.Ma), TenQuyen = "Cập nhật " + m.TenMenu.ToLowerInvariant(), MoTa = m.TieuDe };
        }
    }

    /// <summary>Phân quyền ban đầu (PHANQUYEN): X chỉ quyền xem "Mxx", C thêm quyền cập nhật "MxxC".</summary>
    public static IEnumerable<PhanQuyen> PhanQuyenMacDinh()
    {
        var pq = new Dictionary<NhomQuyenMa, Dictionary<string, string>>
        {
            [NhomQuyenMa.QuanTri] = new() { ["M01"] = "C", ["M02"] = "C", ["M03"] = "C", ["M12"] = "X", ["M14"] = "X", ["M15"] = "C" },
            [NhomQuyenMa.Lop] = new() { ["M03"] = "X", ["M04"] = "C", ["M10"] = "X" },
            [NhomQuyenMa.DaiDoi] = new() { ["M03"] = "C", ["M05"] = "C", ["M08"] = "C", ["M10"] = "X", ["M11"] = "C", ["M12"] = "X", ["M13"] = "X" },
            [NhomQuyenMa.TieuDoan] = new() { ["M03"] = "X", ["M06"] = "C", ["M07"] = "C", ["M10"] = "X", ["M11"] = "C", ["M12"] = "X", ["M13"] = "C" },
            [NhomQuyenMa.HocVien] = new() { ["M03"] = "X", ["M07"] = "C", ["M10"] = "X", ["M11"] = "C", ["M12"] = "X", ["M13"] = "C" },
            [NhomQuyenMa.VeBinh] = new() { ["M09"] = "C", ["M11"] = "C" }
        };
        foreach (var (n, mods) in pq)
        {
            foreach (var (m, q) in mods)
            {
                yield return new PhanQuyen { MaNhom = (byte)n, MaQuyen = Quyen.MaXem(m) };
                if (q == "C")
                {
                    yield return new PhanQuyen { MaNhom = (byte)n, MaQuyen = Quyen.MaCapNhat(m) };
                }
            }
        }
    }
}
