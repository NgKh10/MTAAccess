using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace MTAAccess.Tests;

/// <summary>
/// Chạy ứng dụng thật trong bộ nhớ ở chế độ Demo: mỗi factory dùng một tệp SQLite và thư mục sao lưu tạm riêng,
/// không cần SQL Server, không truy cập mạng.
/// </summary>
public sealed class MtaWebFactory : WebApplicationFactory<Program>
{
    public const string MatKhauMau = "123456";
    private readonly string _cheDo;

    /// <param name="cheDo">Demo hoặc SqlServer (khi SqlServer mà không có chuỗi kết nối, ứng dụng phải tự chuyển sang Demo).</param>
    public MtaWebFactory() : this("Demo")
    {
    }

    internal MtaWebFactory(string cheDo)
    {
        _cheDo = cheDo;
    }

    private readonly string _thuMuc = Path.Combine(Path.GetTempPath(), "mta_test_" + Guid.NewGuid().ToString("N"));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        Directory.CreateDirectory(_thuMuc);
        builder.UseEnvironment("Production");
        builder.UseSetting("HeThong:CheDoDuLieu", _cheDo);
        builder.UseSetting("ConnectionStrings:SqlServer", "");
        builder.UseSetting("HeThong:MatKhauMau", MatKhauMau);
        builder.UseSetting("HeThong:TuDongTaoDuLieuMau", "true");
        builder.UseSetting("HeThong:ThuMucSaoLuu", Path.Combine(_thuMuc, "SaoLuu"));
        builder.UseSetting("ConnectionStrings:Demo", "Data Source=" + Path.Combine(_thuMuc, "test.db"));
        builder.UseSetting("Logging:LogLevel:Default", "Warning");
    }

    public HttpClient TaoClient() => CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, HandleCookies = true });

    /// <summary>Tạo client đã đăng nhập bằng tài khoản mẫu.</summary>
    public async Task<HttpClient> DangNhapAsync(string tenDangNhap, string matKhau = MatKhauMau)
    {
        var c = TaoClient();
        var r = await GuiFormAsync(c, "/Account/Login", "/Account/Login", new() { ["TenDangNhap"] = tenDangNhap, ["MatKhau"] = matKhau });
        Assert.Equal(HttpStatusCode.Redirect, r.StatusCode);
        return c;
    }

    private static readonly Regex MaChongGiaMao = new("name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"", RegexOptions.Compiled);

    /// <summary>Mở trang để lấy mã chống giả mạo rồi gửi form POST (như trình duyệt).</summary>
    public static async Task<HttpResponseMessage> GuiFormAsync(HttpClient c, string trangLayMa, string url, Dictionary<string, string> duLieu)
    {
        var html = await c.GetStringAsync(trangLayMa);
        var m = MaChongGiaMao.Match(html);
        Assert.True(m.Success, "Không tìm thấy mã chống giả mạo trên trang " + trangLayMa);
        var d = new List<KeyValuePair<string, string>>(duLieu) { new("__RequestVerificationToken", WebUtility.HtmlDecode(m.Groups[1].Value)) };
        return await c.PostAsync(url, new FormUrlEncodedContent(d));
    }

    /// <summary>Gửi form có khóa trùng nhau (ví dụ nhiều ô MaDk).</summary>
    public static async Task<HttpResponseMessage> GuiFormAsync(HttpClient c, string trangLayMa, string url, IEnumerable<KeyValuePair<string, string>> duLieu)
    {
        var html = await c.GetStringAsync(trangLayMa);
        var m = MaChongGiaMao.Match(html);
        Assert.True(m.Success, "Không tìm thấy mã chống giả mạo trên trang " + trangLayMa);
        var d = duLieu.Append(new("__RequestVerificationToken", WebUtility.HtmlDecode(m.Groups[1].Value)));
        return await c.PostAsync(url, new FormUrlEncodedContent(d));
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        try
        {
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            Directory.Delete(_thuMuc, true);
        }
        catch (IOException)
        {
        }
    }
}
