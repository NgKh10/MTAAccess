using System.Net;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MTAAccess.Web.Data;
using MTAAccess.Web.Services.Interfaces;

namespace MTAAccess.Tests;

/// <summary>M14 nhật ký kiểm toán (chuỗi băm) và M15 sao lưu, phục hồi. Dùng factory riêng vì kiểm thử sửa dữ liệu.</summary>
public sealed class HeThongTests : IDisposable
{
    private readonly MtaWebFactory _f = new();

    public void Dispose() => _f.Dispose();

    [Fact]
    public async Task NhatKy_KhongGhiMatKhau()
    {
        var c = await _f.DangNhapAsync("admin");
        int maTk;
        using (var s0 = _f.Services.CreateScope())
        {
            maTk = await s0.ServiceProvider.GetRequiredService<ApplicationDbContext>().NguoiDungs.Where(t => t.UserName == "vebinh").Select(t => t.Id).SingleAsync();
        }
        var r = await MtaWebFactory.GuiFormAsync(c, $"/TaiKhoan/DatLaiMatKhau/{maTk}", "/TaiKhoan/DatLaiMatKhau",
            new() { ["MaNd"] = maTk.ToString(), ["TenDangNhap"] = "vebinh", ["MatKhauMoi"] = "MatKhauMoi2026" });
        Assert.Equal(HttpStatusCode.Redirect, r.StatusCode);
        using var scope = _f.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var nk = await db.NhatKys.AsNoTracking().ToListAsync();
        Assert.NotEmpty(nk);
        Assert.DoesNotContain(nk, n => (n.GiaTriMoi ?? "").Contains("MatKhauMoi2026") || (n.GiaTriCu ?? "").Contains("MatKhauMoi2026"));
        Assert.DoesNotContain(nk, n => (n.GiaTriMoi ?? "").Contains("AQAAAA")); // không ghi chuỗi băm mật khẩu Identity
    }

    [Fact]
    public async Task DuLieuMau_CoCauDonVi_VaChuoiBamNhatKyDung()
    {
        using var scope = _f.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var dv = await db.DonVis.AsNoTracking().ToListAsync();
        string[] tieuDoan = ["D1", "D2", "D3", "D4"];
        Assert.Equal(tieuDoan, dv.Where(d => d.MaDvCha == "HV" && d.MaDv.StartsWith('D')).Select(d => d.MaDv).OrderBy(m => m));
        Assert.Equal(15, dv.Count(d => d.MaDvCha != null && tieuDoan.Contains(d.MaDvCha)));
        Assert.Contains(dv, d => d.MaDv == "CNTTC59" && d.MaDvCha == "C159");
        Assert.True(await db.HocViens.CountAsync() > 1000);
        // Mỗi đơn vị một tài khoản, Học viện có thêm tài khoản quản trị.
        Assert.Equal(dv.Count + 1, await db.NguoiDungs.CountAsync());
        var truoc = Array.Empty<byte>();
        foreach (var n in await db.NhatKys.AsNoTracking().OrderBy(n => n.MaNk).ToListAsync())
        {
            Assert.Equal(ApplicationDbContext.TinhMaBam(n, truoc), n.MaBamNoiTiep);
            truoc = n.MaBamNoiTiep!;
        }
    }

    [Fact]
    public async Task LichSuDangNhap_GhiDangNhap_DangXuat_VaThatBai()
    {
        var c = await _f.DangNhapAsync("c158");
        var r = await MtaWebFactory.GuiFormAsync(c, "/", "/Account/Logout", new Dictionary<string, string>());
        Assert.Equal(HttpStatusCode.Redirect, r.StatusCode);
        var sai = _f.CreateClient(new() { AllowAutoRedirect = false });
        await MtaWebFactory.GuiFormAsync(sai, "/Account/Login", "/Account/Login", new() { ["TenDangNhap"] = "c159", ["MatKhau"] = "sai-mat-khau-1" });

        using var scope = _f.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var ls = await db.LichSuDangNhaps.Include(l => l.NguoiDung).AsNoTracking().ToListAsync();
        Assert.Contains(ls, l => l.NguoiDung!.UserName == "c158" && l.TgDangXuat != null);
        // LSDANGNHAP chỉ lưu phiên thành công; lần nhập sai nằm trong NHATKYHD.
        Assert.DoesNotContain(ls, l => l.NguoiDung!.UserName == "c159");
        Assert.True(await db.NhatKys.AnyAsync(n => n.HanhDong == "Đăng nhập thất bại" && n.NguoiDung!.UserName == "c159"));
    }

    [Fact]
    public void CSDL_DungMuoiTamBangTheoERD()
    {
        // Mã phải khớp ERD của báo cáo: 18 bảng nghiệp vụ, hệ thống; thêm 3 bảng phụ của ASP.NET Core Identity cho NGUOIDUNG.
        using var scope = _f.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var bang = db.Model.GetEntityTypes().Select(e => e.GetTableName()).Where(t => t != null).Distinct().OrderBy(t => t).ToList();
        string[] erd =
        [
            "CAPBAC", "CAPPHATGIAY", "CHUCVU", "CT_THINGOAINGU", "DONVI", "GIAYRAVAO", "HOCVIEN", "LSDANGNHAP", "LUOTRAVAO", "NGUOIDUNG",
            "NHATKYHD", "NHOMND", "PHANQUYEN", "QUYEN", "RANGOAI", "THINGOAINGU", "TRANHTHU", "VIPHAM"
        ];
        string[] identity = ["NGUOIDUNG_CLAIM", "NGUOIDUNG_DANGNHAP_NGOAI", "NGUOIDUNG_TOKEN"];
        Assert.Equal(erd.Concat(identity).OrderBy(t => t, StringComparer.Ordinal), bang, StringComparer.Ordinal);
        Assert.Equal(13, db.Model.FindEntityType(typeof(MTAAccess.Web.Models.Entities.TranhThu))!.GetProperties().Count());
    }

    [Fact]
    public async Task PhanQuyen_HaiQuyenMoiMoDun_XemVaCapNhat()
    {
        using var scope = _f.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        Assert.True(await db.Quyens.AnyAsync(q => q.MaQuyen == "M05") && await db.Quyens.AnyAsync(q => q.MaQuyen == "M05C"));
        // Vệ binh có quyền cập nhật M09 (ghi lượt ra vào), không có quyền M05.
        Assert.True(await db.PhanQuyens.AnyAsync(p => p.MaNhom == 6 && p.MaQuyen == "M09C"));
        Assert.False(await db.PhanQuyens.AnyAsync(p => p.MaNhom == 6 && p.MaQuyen.StartsWith("M05")));
        // Lớp chỉ xem M03 (không có M03C).
        Assert.True(await db.PhanQuyens.AnyAsync(p => p.MaNhom == 2 && p.MaQuyen == "M03"));
        Assert.False(await db.PhanQuyens.AnyAsync(p => p.MaNhom == 2 && p.MaQuyen == "M03C"));
    }

    [Fact]
    public async Task NhatKy_SuaNgoaiChuongTrinh_BiPhatHien()
    {
        await _f.DangNhapAsync("admin"); // sinh thêm dòng nhật ký
        using var scope = _f.Services.CreateScope();
        var nkSvc = scope.ServiceProvider.GetRequiredService<INhatKyService>();
        var (soDong, loi) = await nkSvc.KiemTraToanVenAsync();
        Assert.True(soDong > 0);
        Assert.Null(loi);

        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var dong = await db.NhatKys.OrderBy(n => n.MaNk).Skip(1).FirstAsync();
        await db.NhatKys.Where(n => n.MaNk == dong.MaNk).ExecuteUpdateAsync(s => s.SetProperty(n => n.HanhDong, "SUA_TRAI_PHEP"));
        var (_, loiSau) = await nkSvc.KiemTraToanVenAsync();
        Assert.Equal(dong.MaNk, loiSau);
    }

    [Fact]
    public async Task SaoLuu_PhucHoi_DuaDuLieuVeTrangThaiCu()
    {
        var c = await _f.DangNhapAsync("admin");
        var tao = await MtaWebFactory.GuiFormAsync(c, "/SaoLuu", "/SaoLuu/Tao", new() { ["ghiChu"] = "Kiểm thử" });
        Assert.Equal(HttpStatusCode.Redirect, tao.StatusCode);
        var trang = await c.GetStringAsync("/SaoLuu");
        var so = Regex.Matches(trang, @"/SaoLuu/TaiVe/(\d+)").Select(m => int.Parse(m.Groups[1].Value)).Max();

        string tenCu;
        using (var scope = _f.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var dv = await db.DonVis.OrderBy(d => d.MaDv).FirstAsync();
            tenCu = dv.TenDv;
            dv.TenDv = "Tên đã bị đổi";
            await db.SaveChangesAsync();
        }

        var phucHoi = await MtaWebFactory.GuiFormAsync(c, $"/SaoLuu/XacNhan?hanhDong=phuc_hoi&so={so}", "/SaoLuu/XacNhan",
            new() { ["HanhDong"] = "phuc_hoi", ["So"] = so.ToString(), ["LyDo"] = "Kiểm thử phục hồi" });
        Assert.Equal(HttpStatusCode.Redirect, phucHoi.StatusCode);

        using (var scope = _f.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var dv = await db.DonVis.OrderBy(d => d.MaDv).FirstAsync();
            Assert.Equal(tenCu, dv.TenDv);
        }
        // Trước khi phục hồi hệ thống tự sao lưu dữ liệu hiện tại.
        var sau = await c.GetStringAsync("/SaoLuu");
        Assert.True(Regex.Matches(sau, @"/SaoLuu/TaiVe/(\d+)").Select(m => int.Parse(m.Groups[1].Value)).Max() > so);
    }

    [Fact]
    public async Task PhucHoi_KhongCoLyDo_BiTuChoi()
    {
        var c = await _f.DangNhapAsync("admin");
        var r = await MtaWebFactory.GuiFormAsync(c, "/SaoLuu/XacNhan?hanhDong=du_lieu_mau", "/SaoLuu/XacNhan",
            new() { ["HanhDong"] = "du_lieu_mau", ["LyDo"] = "" });
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        Assert.Contains("Phải nhập lý do", await r.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task TepSaoLuuBiSua_KhongDuocPhucHoi()
    {
        var c = await _f.DangNhapAsync("admin");
        var html = await c.GetStringAsync("/SaoLuu");
        var token = Regex.Match(html, "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"").Groups[1].Value;
        using var noiDung = new MultipartFormDataContent
        {
            { new StringContent(WebUtility.HtmlDecode(token)), "__RequestVerificationToken" },
            { new StringContent("Kiểm thử tệp giả"), "lyDo" },
            { new ByteArrayContent("{\"phien_ban\":1,\"ma_bam\":\"00\",\"du_lieu\":{}}"u8.ToArray()), "tep", "gia.json" }
        };
        var r = await c.PostAsync("/SaoLuu/PhucHoiTuTep", noiDung);
        Assert.Equal(HttpStatusCode.Redirect, r.StatusCode);
        var sau = await c.GetStringAsync("/SaoLuu");
        Assert.Contains("msg-err", sau);
    }
}
