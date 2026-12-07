using MTAAccess.Web.Models.NghiepVu;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MTAAccess.Web.Data;
using System.Net;
using System.Text.RegularExpressions;

namespace MTAAccess.Tests;

/// <summary>Khởi động ứng dụng, điều hướng, hiển thị Razor, chạy ngoại tuyến (không CDN), xử lý lỗi.</summary>
public sealed class KhoiDongVaGiaoDienTests : IClassFixture<MtaWebFactory>
{
    private readonly MtaWebFactory _f;

    public KhoiDongVaGiaoDienTests(MtaWebFactory f)
    {
        _f = f;
    }

    [Fact]
    public async Task TrangDangNhap_HienThiLogoVaThongBaoThuNghiem()
    {
        var c = _f.TaoClient();
        var r = await c.GetAsync("/Account/Login");
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        var html = await r.Content.ReadAsStringAsync();
        Assert.Contains("MTA Access", html);
        Assert.Contains("/images/logo-mta.webp", html);
        Assert.Contains("dữ liệu giả lập", html);
        Assert.Contains("__RequestVerificationToken", html);
    }

    [Theory]
    [InlineData("/css/site.css", "text/css")]
    [InlineData("/js/site.js", "javascript")]
    [InlineData("/images/logo-mta.webp", "image/webp")]
    [InlineData("/lib/jquery/dist/jquery.min.js", "javascript")]
    public async Task TaiNguyenTinh_PhucVuCucBo(string url, string kieu)
    {
        var r = await _f.TaoClient().GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        Assert.Contains(kieu, r.Content.Headers.ContentType!.MediaType);
    }

    [Fact]
    public async Task ChuaDangNhap_BiChuyenVeTrangDangNhap()
    {
        var r = await _f.TaoClient().GetAsync("/DanhSachDeNghi");
        Assert.Equal(HttpStatusCode.Redirect, r.StatusCode);
        Assert.Contains("/Account/Login", r.Headers.Location!.ToString());
    }

    public static TheoryData<string, string> TrangTheoVaiTro => new()
    {
        { "admin", "/" }, { "admin", "/TaiKhoan" }, { "admin", "/PhanQuyen" }, { "admin", "/NhatKy" }, { "admin", "/SaoLuu" },
        { "admin", "/DonVi" }, { "admin", "/DanhMuc?tab=quy_dinh" }, { "admin", "/NhatKy?bang=RANGOAI" }, { "admin", "/HocVien" }, { "admin", "/HocVien/Them" },
        { "admin", "/BaoCao" }, { "admin", "/TaiKhoan/Them" }, { "admin", "/NhatKy?bang=THINGOAINGU" }, { "lt.cntta59", "/DanhSachDeNghi?tab=gui" }, { "admin", "/NhatKy?tab=dn" },
        { "lt.cntta59", "/DanhSachDeNghi" }, { "lt.cntta59", "/LichSu" },
        { "c159", "/XetDuyet" }, { "c159", "/XetDuyet?tab=da" }, { "c159", "/XetDuyet?tab=ds" }, { "c159", "/CapGiay" }, { "c159", "/CapGiay?tab=comat" },
        { "c159", "/GiayRaVao" }, { "c159", "/ViPham" }, { "c159", "/ViPham?tab=vp" }, { "c159", "/DieuHanh" }, { "c159", "/BaoCao?tab=giay" },
        { "d1", "/TongHop" }, { "d1", "/TongHop?tab=nn" }, { "d1", "/TongHop?tab=dd" },
        { "d1", "/PheDuyet" }, { "d1", "/PheDuyet?tab=da" }, { "vanphong", "/PheDuyet" },
        { "vebinh", "/LuotRaVao" }, { "vebinh", "/ViPham/Them" }, { "vebinh", "/LuotRaVao?ma=581108" }, { "vebinh", "/" },
        { "c158", "/" }, { "c158", "/GiayRaVao" }, { "c158", "/LichSu/HoSo?maHv=581108" }, { "c158", "/BaoCao?tab=loai" }, { "c158", "/LichSu" },
        { "d1", "/" }, { "d1", "/DieuHanh" }, { "vanphong", "/" }, { "vanphong", "/PheDuyet?tab=da" }, { "lt.cntta58", "/" },
        { "admin", "/DanhMuc?tab=cap_bac" }, { "admin", "/DanhMuc?tab=chuc_vu" }
    };

    [Fact]
    public async Task BanIn_GiayTranhThu_CongVan_HienThi()
    {
        string maTt, maNn;
        string soCv;
        using (var scope = _f.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            maTt = DangKy.KhoaTranhThu(await db.TranhThus.Where(t => db.CapPhatGiays.Any(c => c.SoGiayNp == t.SoGiayNp) && t.HocVien!.MaLop.EndsWith("58") && t.HocVien.MaLop.StartsWith("CNTT"))
                .Select(t => t.SoGiayNp).FirstAsync());
            var ct = await db.CtThiNgoaiNgus.FirstAsync(x => x.SoCongVan.EndsWith("CV-D1"));
            maNn = DangKy.KhoaThiNgoaiNgu(ct.SoCongVan, ct.MaHv);
            soCv = await db.ThiNgoaiNgus.Where(t => t.MaDvDeNghi == "D1").Select(t => t.SoCongVan).FirstAsync();
        }
        var c = await _f.DangNhapAsync("c158");
        var tt = await c.GetAsync($"/CapGiay/InGiayTranhThu/{maTt}");
        Assert.Equal(HttpStatusCode.OK, tt.StatusCode);
        Assert.Contains("NP", await tt.Content.ReadAsStringAsync());
        var d = await _f.DangNhapAsync("d1");
        var cv = await d.GetAsync("/TongHop/InCongVan?so=" + Uri.EscapeDataString(soCv));
        Assert.Equal(HttpStatusCode.OK, cv.StatusCode);
        Assert.Contains(soCv, await cv.Content.ReadAsStringAsync());
        foreach (var url in new[] { "/TongHop/InDanhSach?tab=tt", "/TongHop/InDanhSach?tab=nn", "/BaoCao/In?tab=giay", $"/TongHop/InDon/{maNn}" })
        {
            Assert.Equal(HttpStatusCode.OK, (await d.GetAsync(url)).StatusCode);
        }
        var ngay = DateTime.Today.AddDays(-7);
        while (ngay.DayOfWeek != DayOfWeek.Saturday)
        {
            ngay = ngay.AddDays(1);
        }
        Assert.Equal(HttpStatusCode.OK, (await c.GetAsync($"/XetDuyet/InDanhSach?ngayDi={ngay:yyyy-MM-dd}")).StatusCode);
    }

    [Theory]
    [MemberData(nameof(TrangTheoVaiTro))]
    public async Task MoiManHinh_HienThiDungLayout(string taiKhoan, string url)
    {
        var c = await _f.DangNhapAsync(taiKhoan);
        var r = await c.GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        var html = await r.Content.ReadAsStringAsync();
        Assert.Contains("class=\"brand-panel\"", html);
        Assert.Contains("class=\"statusbar\"", html);
        Assert.Contains("<nav", html);
        Assert.Contains("Đăng xuất", html);
    }

    [Fact]
    public async Task KhongDungTaiNguyenInternet_KhiChayDemo()
    {
        var c = await _f.DangNhapAsync("c159");
        foreach (var url in new[] { "/", "/XetDuyet", "/BaoCao", "/CapGiay", "/LichSu" })
        {
            var html = await c.GetStringAsync(url);
            var ngoai = Regex.Matches(html, "(src|href)=\"(https?:)?//", RegexOptions.IgnoreCase);
            Assert.True(ngoai.Count == 0, $"Trang {url} tham chiếu tài nguyên bên ngoài.");
        }
    }

    [Fact]
    public async Task Menu_ChiHienMoDunDuocPhanQuyen()
    {
        var c = await _f.DangNhapAsync("vebinh");
        var html = await c.GetStringAsync("/");
        var nav = html[html.IndexOf("<nav", StringComparison.Ordinal)..html.IndexOf("</nav>", StringComparison.Ordinal)];
        Assert.Contains("Ra vào cổng", nav);
        Assert.DoesNotContain("Sao lưu, phục hồi", nav);
        Assert.DoesNotContain("Tài khoản, phân quyền", nav);
    }

    [Fact]
    public async Task TrangKhongTonTai_TraVe404ThanThien()
    {
        var c = await _f.DangNhapAsync("admin");
        var r = await c.GetAsync("/KhongCoTrangNay");
        Assert.Equal(HttpStatusCode.NotFound, r.StatusCode);
        var html = await r.Content.ReadAsStringAsync();
        Assert.Contains("Không tìm thấy trang", html);
        Assert.DoesNotContain("Exception", html);
    }

    [Fact]
    public async Task BanGhiNgoaiPhamVi_TraVe404()
    {
        var c = await _f.DangNhapAsync("lt.cntta59");
        var r = await c.GetAsync("/DangKy/ChiTiet/999999");
        Assert.Equal(HttpStatusCode.NotFound, r.StatusCode);
    }

    [Fact]
    public async Task TieuDeBaoMat_DuocThietLap()
    {
        var r = await _f.TaoClient().GetAsync("/Account/Login");
        Assert.Equal("DENY", r.Headers.GetValues("X-Frame-Options").Single());
        Assert.Equal("nosniff", r.Headers.GetValues("X-Content-Type-Options").Single());
        Assert.Contains("default-src 'self'", r.Headers.GetValues("Content-Security-Policy").Single());
    }
}
