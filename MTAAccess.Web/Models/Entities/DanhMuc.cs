namespace MTAAccess.Web.Models.Entities;

/// <summary>Bảng CAPBAC: danh mục cấp bậc.</summary>
public class CapBac
{
    /// <summary>ma_capbac.</summary>
    public byte MaCapBac { get; set; }
    /// <summary>ten_capbac.</summary>
    public string TenCapBac { get; set; } = string.Empty;
}

/// <summary>Bảng CHUCVU: danh mục chức vụ.</summary>
public class ChucVu
{
    /// <summary>ma_chucvu.</summary>
    public byte MaChucVu { get; set; }
    /// <summary>ten_chucvu.</summary>
    public string TenChucVu { get; set; } = string.Empty;
}

/// <summary>
/// Khung giờ được ra và giờ phải có mặt theo thứ trong tuần. ERD không có bảng cho quy định này nên khung giờ đọc từ
/// cấu hình (appsettings.json, mục QuyDinh:KhungGio). MaDv rỗng là giờ của Học viện, có giá trị là đại đội quy định chặt hơn.
/// </summary>
public class KhungGio
{
    public string? MaDv { get; set; }
    public LoaiDon LoaiDon { get; set; }
    /// <summary>2…7 là thứ Hai…thứ Bảy, 8 là Chủ nhật.</summary>
    public byte Thu { get; set; }
    public TimeOnly GioRa { get; set; }
    public TimeOnly GioVao { get; set; }

    public static byte ThuCua(DateTime d) => d.DayOfWeek == DayOfWeek.Sunday ? (byte)8 : (byte)((int)d.DayOfWeek + 1);

    public static string TenThu(byte thu) => thu == 8 ? "Chủ nhật" : "Thứ " + (thu switch { 2 => "Hai", 3 => "Ba", 4 => "Tư", 5 => "Năm", 6 => "Sáu", 7 => "Bảy", _ => thu.ToString() });
}

/// <summary>Gợi ý tên vi phạm thường gặp (VIPHAM.ten_vipham là chữ tự do, không có bảng danh mục lỗi).</summary>
public static class GoiYViPham
{
    public static readonly IReadOnlyList<(string Ten, MucDoViPham MucDo)> TatCa =
    [
        (TenViPham.VeMuon, MucDoViPham.TrungBinh),
        (TenViPham.LeTiet, MucDoViPham.Nhe),
        (TenViPham.GiayTo, MucDoViPham.TrungBinh),
        (TenViPham.DoDung, MucDoViPham.NghiemTrong),
        (TenViPham.KhongCoTrongDanhSach, MucDoViPham.NghiemTrong)
    ];

    public static MucDoViPham MucDoCua(string ten)
    {
        foreach (var x in TatCa)
        {
            if (x.Ten == ten)
            {
                return x.MucDo;
            }
        }
        return MucDoViPham.Nhe;
    }
}
