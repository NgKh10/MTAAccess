using MTAAccess.Web.Helpers;

namespace MTAAccess.Tests;

/// <summary>Kiểm thử đơn vị các hàm tiện ích không phụ thuộc cơ sở dữ liệu.</summary>
public sealed class TienIchTests
{
    [Theory]
    [InlineData("=1+2", "'=1+2")]
    [InlineData("@SUM(A1)", "'@SUM(A1)")]
    [InlineData("-5", "-5")]
    [InlineData("a,b", "\"a,b\"")]
    [InlineData("x\"y", "\"x\"\"y\"")]
    [InlineData("Nguyễn Văn A", "Nguyễn Văn A")]
    public void BaoGia_ChongChenCongThucVaGiuTiengViet(string vao, string ra) => Assert.Equal(ra, TepCsv.BaoGia(vao));

    [Fact]
    public void TaoCsv_CoBom()
    {
        var b = TepCsv.Tao(["Mã", "Tên"], [["1", "A"]]);
        Assert.Equal(new byte[] { 0xEF, 0xBB, 0xBF }, b[..3]);
    }

    [Theory]
    [InlineData(1, 10, 10, 1)]
    [InlineData(3, 10, 5, 3)]
    [InlineData(99, 10, 5, 3)]
    [InlineData(-1, 10, 1, 1)]
    public void PhanTrang_GioiHanTrangHopLe(int trang, int coTrang, int soMucTrang, int trangKyVong)
    {
        var t = TrangDuLieu<int>.Tao(Enumerable.Range(1, 25), trang, coTrang);
        Assert.Equal(trangKyVong, t.Trang);
        Assert.Equal(3, t.SoTrang);
        Assert.Equal(25, t.TongSo);
        Assert.True(t.Muc.Count <= coTrang);
        _ = soMucTrang;
    }

    [Theory]
    [InlineData(45, "45 phút")]
    [InlineData(60, "1 giờ")]
    [InlineData(135, "2 giờ 15 phút")]
    public void ThoiLuong_HienThiDung(int phut, string ky) => Assert.Equal(ky, ThoiGian.ThoiLuong(phut));

    [Fact]
    public void DauTuan_LaThuHai()
    {
        var d = ThoiGian.DauTuan(new DateTime(2026, 12, 6));
        Assert.Equal(DayOfWeek.Monday, d.DayOfWeek);
        Assert.Equal(new DateTime(2026, 11, 30), d.Date);
    }
}
