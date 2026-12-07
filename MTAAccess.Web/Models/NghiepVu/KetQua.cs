namespace MTAAccess.Web.Models.NghiepVu;

/// <summary>Kết quả thống nhất mà Service trả về cho Controller.</summary>
public class KetQua
{
    public bool ThanhCong { get; init; }
    public string ThongBao { get; init; } = string.Empty;
    public IReadOnlyList<string> Loi { get; init; } = Array.Empty<string>();
    public IReadOnlyList<string> CanhBao { get; init; } = Array.Empty<string>();
    /// <summary>Có cảnh báo cần người dùng xác nhận lại trước khi ghi.</summary>
    public bool CanXacNhan => !ThanhCong && Loi.Count == 0 && CanhBao.Count > 0;

    public static KetQua Ok(string thongBao = "") => new() { ThanhCong = true, ThongBao = thongBao };
    public static KetQua Fail(string loi) => new() { ThongBao = loi, Loi = [loi] };
    public static KetQua Fail(IReadOnlyList<string> loi, string thongBao = "Dữ liệu chưa hợp lệ.") => new() { ThongBao = thongBao, Loi = loi };
    public static KetQua XacNhan(IReadOnlyList<string> canhBao) => new() { ThongBao = "Cần xác nhận cảnh báo.", CanhBao = canhBao };
}

public sealed class KetQua<T> : KetQua
{
    public T? DuLieu { get; init; }

    public static KetQua<T> Ok(T duLieu, string thongBao = "") => new() { ThanhCong = true, ThongBao = thongBao, DuLieu = duLieu };
    public static new KetQua<T> Fail(string loi) => new() { ThongBao = loi, Loi = [loi] };
}
