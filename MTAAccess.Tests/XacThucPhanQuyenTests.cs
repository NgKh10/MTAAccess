using System.Net;

namespace MTAAccess.Tests;

/// <summary>Xác thực (Identity), khóa tài khoản, phân quyền phía máy chủ, chống CSRF, kiểm tra dữ liệu đầu vào.</summary>
public sealed class XacThucPhanQuyenTests : IClassFixture<MtaWebFactory>
{
    private readonly MtaWebFactory _f;

    public XacThucPhanQuyenTests(MtaWebFactory f)
    {
        _f = f;
    }

    [Fact]
    public async Task DangNhapSai_BaoLoiChung_KhongLoTaiKhoanTonTai()
    {
        var c = _f.TaoClient();
        var r1 = await MtaWebFactory.GuiFormAsync(c, "/Account/Login", "/Account/Login", new() { ["TenDangNhap"] = "khong_co", ["MatKhau"] = "abc123" });
        var r2 = await MtaWebFactory.GuiFormAsync(c, "/Account/Login", "/Account/Login", new() { ["TenDangNhap"] = "c158", ["MatKhau"] = "sai999" });
        Assert.Equal(HttpStatusCode.OK, r1.StatusCode);
        Assert.Contains("Tên đăng nhập hoặc mật khẩu không đúng", await r1.Content.ReadAsStringAsync());
        Assert.Contains("không đúng", await r2.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task NhapSai5Lan_TaiKhoanBiTamKhoa()
    {
        var c = _f.TaoClient();
        HttpResponseMessage? r = null;
        for (var i = 0; i < 5; i++)
        {
            r = await MtaWebFactory.GuiFormAsync(c, "/Account/Login", "/Account/Login", new() { ["TenDangNhap"] = "lt.cnttb58", ["MatKhau"] = "sai" + i + "x1" });
        }
        Assert.Contains("tạm khóa", await r!.Content.ReadAsStringAsync());
        var dung = await MtaWebFactory.GuiFormAsync(c, "/Account/Login", "/Account/Login", new() { ["TenDangNhap"] = "lt.cnttb58", ["MatKhau"] = MtaWebFactory.MatKhauMau });
        Assert.Equal(HttpStatusCode.OK, dung.StatusCode);
        Assert.Contains("tạm khóa", await dung.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task DangNhapDung_VaoTrangLamViec_DangXuatHuyPhien()
    {
        var c = await _f.DangNhapAsync("c158");
        Assert.Equal(HttpStatusCode.OK, (await c.GetAsync("/")).StatusCode);
        var r = await MtaWebFactory.GuiFormAsync(c, "/", "/Account/Logout", new Dictionary<string, string>());
        Assert.Equal(HttpStatusCode.Redirect, r.StatusCode);
        var sau = await c.GetAsync("/");
        Assert.Equal(HttpStatusCode.Redirect, sau.StatusCode);
        Assert.Contains("/Account/Login", sau.Headers.Location!.ToString());
    }

    [Theory]
    [InlineData("vebinh", "/SaoLuu")]
    [InlineData("vebinh", "/TaiKhoan")]
    [InlineData("lt.cntta59", "/XetDuyet")]
    [InlineData("lt.cntta59", "/NhatKy")]
    [InlineData("c159", "/PheDuyet")]
    [InlineData("admin", "/LuotRaVao")]
    public async Task KhongDuocCapQuyen_BiTuChoiPhiaMayChu(string taiKhoan, string url)
    {
        var c = await _f.DangNhapAsync(taiKhoan);
        var r = await c.GetAsync(url);
        Assert.Equal(HttpStatusCode.Redirect, r.StatusCode);
        Assert.Contains("/Account/AccessDenied", r.Headers.Location!.ToString());
    }

    [Fact]
    public async Task ThaoTacGhi_KhongCoQuyenCapNhat_BiTuChoiDuGoiTrucTiep()
    {
        // Vệ binh gọi thẳng URL khóa tài khoản (không qua menu) vẫn bị máy chủ chặn.
        var c = await _f.DangNhapAsync("vebinh");
        var r = await MtaWebFactory.GuiFormAsync(c, "/LuotRaVao", "/TaiKhoan/Khoa?id=admin&khoa=true", new Dictionary<string, string>());
        Assert.Equal(HttpStatusCode.Redirect, r.StatusCode);
        Assert.Contains("/Account/AccessDenied", r.Headers.Location!.ToString());
    }

    [Fact]
    public async Task PostKhongCoMaChongGiaMao_BiTuChoi400()
    {
        var c = await _f.DangNhapAsync("admin");
        var r = await c.PostAsync("/SaoLuu/Tao", new FormUrlEncodedContent([new("ghiChu", "x")]));
        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
    }

    [Fact]
    public async Task DoiMatKhau_MatKhauYeu_BaoLoiKiemTraDuLieu()
    {
        var c = await _f.DangNhapAsync("c158");
        var r = await MtaWebFactory.GuiFormAsync(c, "/Account/DoiMatKhau", "/Account/DoiMatKhau",
            new() { ["MatKhauCu"] = MtaWebFactory.MatKhauMau, ["MatKhauMoi"] = "abc", ["NhapLai"] = "abc" });
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        Assert.Contains("field-validation-error", await r.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task ChuyenHuongSauDangNhap_ChiChapNhanDiaChiNoiBo()
    {
        var c = _f.TaoClient();
        var r = await MtaWebFactory.GuiFormAsync(c, "/Account/Login", "/Account/Login",
            new() { ["TenDangNhap"] = "c158", ["MatKhau"] = MtaWebFactory.MatKhauMau, ["ReturnUrl"] = "https://vi-du.invalid/" });
        Assert.Equal(HttpStatusCode.Redirect, r.StatusCode);
        Assert.Equal("/", r.Headers.Location!.ToString());
    }

    [Fact]
    public async Task NoiDungNguoiDung_DuocMaHoaHtml()
    {
        var c = await _f.DangNhapAsync("admin");
        var r = await c.GetAsync("/LichSu/TraCuu?tuKhoa=" + Uri.EscapeDataString("<script>alert(1)</script>"));
        Assert.Equal(HttpStatusCode.Redirect, r.StatusCode); // quản trị không có quyền M10
        var c2 = await _f.DangNhapAsync("c159");
        var html = await c2.GetStringAsync("/LichSu/TraCuu?tuKhoa=" + Uri.EscapeDataString("<script>alert(1)</script>"));
        Assert.DoesNotContain("<script>alert(1)</script>", html);
        Assert.Contains("&lt;script&gt;", html);
    }
}
