using MTAAccess.Web.Models.NghiepVu;
using System.Net;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MTAAccess.Web.Data;
using MTAAccess.Web.Models.Enums;

namespace MTAAccess.Tests;

/// <summary>Quy trình nghiệp vụ trên dữ liệu giả lập: lập danh sách, đăng ký, kiểm tra dữ liệu, xét duyệt, cấp giấy; tìm kiếm, lọc, phân trang, báo cáo.</summary>
public sealed class NghiepVuTests : IClassFixture<MtaWebFactory>
{
    private readonly MtaWebFactory _f;

    public NghiepVuTests(MtaWebFactory f)
    {
        _f = f;
    }

    private static DateTime ThuBayToi()
    {
        var d = DateTime.Today.AddDays(1);
        while (d.DayOfWeek != DayOfWeek.Saturday)
        {
            d = d.AddDays(1);
        }
        return d;
    }

    [Fact]
    public async Task QuyTrinh_LapDanhSach_DangKy_Gui_Duyet_CapGiay()
    {
        // 1. Lớp trưởng mở form lập đơn (đơn lưu nháp trong RANGOAI, trangthai_duyet = 0).
        var lt = await _f.DangNhapAsync("lt.cntta59");
        var trangThem = "/DangKy/Them";
        var form = await lt.GetStringAsync(trangThem);
        var chonHv = form[form.IndexOf("name=\"MaHv\"", StringComparison.Ordinal)..];
        var maHv = Regex.Match(chonHv, "<option value=\"([^\"]+)\"").Groups[1].Value;
        Assert.False(string.IsNullOrEmpty(maHv));

        // 2. Thời gian về trước thời gian đi bị từ chối (kiểm tra dữ liệu đầu vào phía máy chủ).
        var ngay = ThuBayToi();
        var sai = await MtaWebFactory.GuiFormAsync(lt, trangThem, "/DangKy/Luu", new()
        {
            ["MaHv"] = maHv, ["LoaiChon"] = "NGAY_NGHI", ["NoiDen"] = "Nhà người thân, Cầu Giấy",
            ["TgDi"] = ngay.AddHours(10).ToString("yyyy-MM-ddTHH:mm"), ["TgVe"] = ngay.AddHours(8).ToString("yyyy-MM-ddTHH:mm"), ["LyDo"] = "Thăm gia đình"
        });
        Assert.Equal(HttpStatusCode.OK, sai.StatusCode);
        Assert.Contains("field-validation-error", await sai.Content.ReadAsStringAsync());

        // 3. Đơn hợp lệ.
        var dung = await MtaWebFactory.GuiFormAsync(lt, trangThem, "/DangKy/Luu", new()
        {
            ["MaHv"] = maHv, ["LoaiChon"] = "NGAY_NGHI", ["NoiDen"] = "Nhà người thân, Cầu Giấy",
            ["TgDi"] = ngay.AddHours(8).ToString("yyyy-MM-ddTHH:mm"), ["TgVe"] = ngay.AddHours(20).ToString("yyyy-MM-ddTHH:mm"),
            ["LyDo"] = "Thăm gia đình", ["XacNhanCanhBao"] = "true"
        });
        Assert.True(dung.StatusCode == HttpStatusCode.Redirect, "Lưu đơn thất bại: " + Regex.Replace(Regex.Match(await dung.Content.ReadAsStringAsync(), "msg-err[\\s\\S]{0,1500}").Value, "<[^>]+>", " "));
        var trangDs = await lt.GetStringAsync("/DanhSachDeNghi");
        var maDk = "R" + Regex.Matches(trangDs, @"/DangKy/(?:ChiTiet|Sua)/R(\d+)").Select(m => int.Parse(m.Groups[1].Value)).DefaultIfEmpty().Max();
        Assert.NotEqual("R0", maDk);

        // 4. Lớp gửi toàn bộ đơn nháp lên đại đội.
        var gui = await MtaWebFactory.GuiFormAsync(lt, "/DanhSachDeNghi", "/DanhSachDeNghi/Gui", new());
        Assert.Equal(HttpStatusCode.Redirect, gui.StatusCode);
        Assert.Contains("Chờ Đại đội xét duyệt", await lt.GetStringAsync($"/DangKy/ChiTiet/{maDk}"));

        // 5. Lớp trưởng không được tự duyệt (kiểm tra quyền phía máy chủ).
        var tuDuyet = await MtaWebFactory.GuiFormAsync(lt, "/DanhSachDeNghi", "/XetDuyet/QuyetDinh", new() { ["MaDk"] = maDk, ["DongY"] = "true" });
        Assert.Contains("/Account/AccessDenied", tuDuyet.Headers.Location!.ToString());

        // 6. Tài khoản Đại đội 159 duyệt (ngày nghỉ chỉ cần cấp đại đội, bắt buộc ghi người ký) rồi phát vé từ tủ vé.
        var c = await _f.DangNhapAsync("c159");
        var khongKy = await MtaWebFactory.GuiFormAsync(c, "/XetDuyet", "/XetDuyet/QuyetDinh", new() { ["MaDk"] = maDk, ["DongY"] = "true", ["BoQuaDeXuat"] = "true" });
        Assert.Equal(HttpStatusCode.Redirect, khongKy.StatusCode);
        Assert.Contains("Chờ Đại đội xét duyệt", await c.GetStringAsync($"/DangKy/ChiTiet/{maDk}"));
        var duyet = await MtaWebFactory.GuiFormAsync(c, "/XetDuyet", "/XetDuyet/QuyetDinh",
            new() { ["MaDk"] = maDk, ["DongY"] = "true", ["BoQuaDeXuat"] = "true", ["NguoiKy"] = "Đại úy Nguyễn Văn A" });
        Assert.Equal(HttpStatusCode.Redirect, duyet.StatusCode);
        Assert.Contains("Đã duyệt, chưa phát vé", await c.GetStringAsync($"/DangKy/ChiTiet/{maDk}"));
        var trangCap = await c.GetStringAsync("/CapGiay");
        var chon = trangCap[..trangCap.IndexOf($"id=\"cap-{maDk}\"", StringComparison.Ordinal)];
        chon = chon[chon.LastIndexOf("name=\"soGiay\"", StringComparison.Ordinal)..];
        var soVe = Regex.Match(chon, "<option value=\"([^\"]+)\"").Groups[1].Value;
        Assert.StartsWith("159-", soVe);
        var cap = await MtaWebFactory.GuiFormAsync(c, "/CapGiay", "/CapGiay/Cap", new() { ["maDk"] = maDk, ["soGiay"] = soVe });
        Assert.Equal(HttpStatusCode.Redirect, cap.StatusCode);
        var ct = await c.GetStringAsync($"/DangKy/ChiTiet/{maDk}");
        Assert.Contains("Đã phát vé, chưa ra cổng", ct);
        Assert.Contains("Vé " + soVe, ct);

        // 7. Thao tác được ghi nhật ký kiểm toán.
        var admin = await _f.DangNhapAsync("admin");
        var nk = await admin.GetStringAsync("/NhatKy?bang=CAPPHATGIAY");
        Assert.Contains("CAPPHATGIAY", nk);
    }

    [Fact]
    public async Task Cong_ChiSoatVe_DaiDoi_XacNhanCoMat_ThuVe()
    {
        int raHomNay, daVao;
        using (var scope = _f.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var homNay = DateTime.Now.Date;
            raHomNay = await db.CapPhatGiays.Where(c => c.MaRaNgoai != null && c.TgThu == null && !db.LuotRaVaos.Any(l => l.MaLanCap == c.MaLanCap)
                    && c.RaNgoai!.TgRa >= homNay && c.RaNgoai.TgRa < homNay.AddDays(1))
                .Select(c => c.MaRaNgoai!.Value).FirstAsync();
            daVao = await db.CapPhatGiays.Where(c => c.MaRaNgoai != null && c.TgThu == null && db.LuotRaVaos.Any(l => l.MaLanCap == c.MaLanCap && l.Huong == HuongRaVao.Vao)
                    && !db.LuotRaVaos.Any(l => l.MaLanCap == c.MaLanCap && l.Huong == HuongRaVao.CoMat))
                .Select(c => c.MaRaNgoai!.Value).FirstAsync();
        }

        // Vệ binh ghi lượt ra: vé chuyển sang "đang giữ ở cổng".
        var vb = await _f.DangNhapAsync("vebinh");
        var ra = await MtaWebFactory.GuiFormAsync(vb, "/LuotRaVao", "/LuotRaVao/Ghi",
            new() { ["MaDk"] = DangKy.KhoaRaNgoai(raHomNay), ["Huong"] = "Ra", ["DatYeuCau"] = "true" });
        Assert.Equal(HttpStatusCode.Redirect, ra.StatusCode);

        // Đại đội 158 xác nhận có mặt: vé trả về tủ, đơn hoàn thành.
        var c = await _f.DangNhapAsync("c158");
        var cm = await MtaWebFactory.GuiFormAsync(c, "/CapGiay?tab=comat", "/CapGiay/XacNhanCoMat", new() { ["maDk"] = DangKy.KhoaRaNgoai(daVao) });
        Assert.Equal(HttpStatusCode.Redirect, cm.StatusCode);

        using var scope2 = _f.Services.CreateScope();
        var db2 = scope2.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var veRa = await db2.CapPhatGiays.Include(g => g.GiayRaVao).Where(g => g.MaRaNgoai == raHomNay).SingleAsync();
        Assert.Equal(TrangThaiTichKe.DangGiuOCong, veRa.GiayRaVao!.TrangThaiTichKe);
        Assert.True(await db2.LuotRaVaos.AnyAsync(l => l.MaLanCap == veRa.MaLanCap && l.Huong == HuongRaVao.Ra));
        var veVao = await db2.CapPhatGiays.Include(g => g.GiayRaVao).SingleAsync(g => g.MaRaNgoai == daVao);
        Assert.True(await db2.LuotRaVaos.AnyAsync(l => l.MaLanCap == veVao.MaLanCap && l.Huong == HuongRaVao.CoMat));
        Assert.NotNull(veVao.TgThu);
        Assert.Equal(TrangThaiGiay.TrongKho, veVao.GiayRaVao!.TrangThai);
        Assert.Contains("Hoàn thành", await c.GetStringAsync($"/DangKy/ChiTiet/{DangKy.KhoaRaNgoai(daVao)}"));
    }

    [Fact]
    public async Task TuChoiDangKy_BatBuocNhapLyDo()
    {
        var c = await _f.DangNhapAsync("c159");
        var html = await c.GetStringAsync("/XetDuyet");
        var maDk = Regex.Match(html, "name=\"MaDk\" value=\"([^\"]+)\"").Groups[1].Value;
        Assert.False(string.IsNullOrEmpty(maDk), "Dữ liệu mẫu phải có đăng ký chờ Đại đội 159 duyệt.");
        var r = await MtaWebFactory.GuiFormAsync(c, "/XetDuyet", "/XetDuyet/QuyetDinh", new() { ["MaDk"] = maDk, ["DongY"] = "false", ["LyDo"] = "" });
        Assert.Equal(HttpStatusCode.Redirect, r.StatusCode);
        var sau = await c.GetStringAsync("/XetDuyet");
        Assert.Contains("Phải nhập lý do khi không duyệt", sau);
    }

    [Fact]
    public async Task TimKiem_Loc_PhanTrang()
    {
        var c = await _f.DangNhapAsync("admin");
        var t1 = await c.GetStringAsync("/HocVien");
        Assert.Contains("class=\"pager", t1);
        var t2 = await c.GetAsync("/HocVien?trang=2");
        Assert.Equal(HttpStatusCode.OK, t2.StatusCode);
        Assert.NotEqual(t1, await t2.Content.ReadAsStringAsync());
        var t999 = await c.GetAsync("/HocVien?trang=999");
        Assert.Equal(HttpStatusCode.OK, t999.StatusCode);

        var loc = await c.GetStringAsync("/NhatKy?bang=sao_luu_khong_co");
        Assert.DoesNotContain("/NhatKy/ChiTiet/", loc);
        var loc2 = await c.GetStringAsync("/NhatKy?taiKhoan=1");
        Assert.Contains("/NhatKy/ChiTiet/", loc2);

        var d = await _f.DangNhapAsync("c159");
        var traCuu = await d.GetStringAsync("/LichSu/TraCuu?tuKhoa=5912");
        Assert.Contains("/LichSu/HoSo", traCuu);
        var ls = await d.GetAsync("/LichSu?TuKhoa=khong-ton-tai-xyz");
        Assert.Equal(HttpStatusCode.OK, ls.StatusCode);
    }

    [Theory]
    [InlineData("/BaoCao")]
    [InlineData("/BaoCao?tab=giay")]
    [InlineData("/BaoCao?tab=vp")]
    [InlineData("/BaoCao?nhanh=30")]
    [InlineData("/BaoCao?nhanh=thang")]
    public async Task BaoCaoThongKe_HienThi(string url)
    {
        var c = await _f.DangNhapAsync("c159");
        var r = await c.GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        Assert.Contains("<table", await r.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task XuatCsv_CoBomVaDungKieu()
    {
        var c = await _f.DangNhapAsync("c159");
        foreach (var url in new[] { "/BaoCao/XuatCsv", "/LichSu/XuatCsv" })
        {
            var r = await c.GetAsync(url);
            Assert.Equal(HttpStatusCode.OK, r.StatusCode);
            Assert.Equal("text/csv", r.Content.Headers.ContentType!.MediaType);
            var b = await r.Content.ReadAsByteArrayAsync();
            Assert.True(b.Length > 3 && b[0] == 0xEF && b[1] == 0xBB && b[2] == 0xBF);
        }
    }

    [Fact]
    public async Task Dashboard_HienThiSoLieuTheoVaiTro()
    {
        var c = await _f.DangNhapAsync("c159");
        var html = await c.GetStringAsync("/");
        Assert.Contains("class=\"stat", html);
    }
}
