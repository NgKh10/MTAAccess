namespace MTAAccess.Web.Helpers;

/// <summary>Các phép tính thời gian dùng chung. Hệ thống làm việc theo giờ địa phương, độ chính xác đến phút.</summary>
public static class ThoiGian
{
    public static DateTime CatGiay(DateTime t) => new(t.Year, t.Month, t.Day, t.Hour, t.Minute, 0, DateTimeKind.Unspecified);

    /// <summary>Thứ Hai đầu tuần lúc 00:00.</summary>
    public static DateTime DauTuan(DateTime d)
    {
        var lech = ((int)d.DayOfWeek + 6) % 7;
        return d.Date.AddDays(-lech);
    }

    public static int SoPhut(DateTime tu, DateTime den) => (int)Math.Round((den - tu).TotalMinutes);

    public static string ThoiLuong(int phut)
    {
        if (phut < 60)
        {
            return phut + " phút";
        }
        var gio = phut / 60;
        var du = phut % 60;
        return gio + " giờ" + (du > 0 ? " " + du + " phút" : string.Empty);
    }

    public static string Ngay(DateTime? t) => t?.ToString("dd/MM/yyyy") ?? string.Empty;
    public static string Ngay(DateOnly? t) => t?.ToString("dd/MM/yyyy") ?? string.Empty;
    public static string NgayGio(DateTime? t, bool giay = false) => t?.ToString(giay ? "dd/MM/yyyy HH:mm:ss" : "dd/MM/yyyy HH:mm") ?? string.Empty;
    public static string Gio(DateTime? t) => t?.ToString("HH:mm") ?? string.Empty;

    /// <summary>"dd/MM/yyyy HH:mm" và giờ kết thúc (chỉ giờ nếu cùng ngày) cho cột thời gian.</summary>
    public static string DenLuc(DateTime di, DateTime ve) => di.Date == ve.Date ? Gio(ve) : NgayGio(ve);
}
