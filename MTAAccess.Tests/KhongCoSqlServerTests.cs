using System.Net;

namespace MTAAccess.Tests;

/// <summary>Cấu hình chế độ SQL Server nhưng máy không có SQL Server: ứng dụng vẫn khởi động, tự chuyển sang Demo và báo trên thanh trạng thái.</summary>
public sealed class KhongCoSqlServerTests
{
    [Fact]
    public async Task ThieuChuoiKetNoi_TuChuyenSangDemo()
    {
        using var f = new MtaWebFactory("SqlServer");
        var c = await f.DangNhapAsync("admin");
        var r = await c.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        Assert.Contains("Demo", await r.Content.ReadAsStringAsync());
    }
}
