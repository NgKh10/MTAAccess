namespace MTAAccess.Web.Models.NghiepVu;

/// <summary>Mức đề xuất của hệ thống cho người xét duyệt (mô đun hỗ trợ ra quyết định).</summary>
public enum MucDeXuat
{
    DeNghiDuyet = 0,
    CanNhac = 1,
    KhongDeNghi = 2
}

public sealed record DeXuat(MucDeXuat Muc, IReadOnlyList<string> CanCu)
{
    public string VanBan => Muc switch
    {
        MucDeXuat.DeNghiDuyet => "Đề nghị duyệt",
        MucDeXuat.CanNhac => "Cân nhắc",
        _ => "Không đề nghị"
    };

    public string Css => Muc switch
    {
        MucDeXuat.DeNghiDuyet => "st-ok",
        MucDeXuat.CanNhac => "st-wait",
        _ => "st-err"
    };
}

/// <summary>
/// Chỉ tiêu ra ngoài (ra ngoài và tranh thủ, dùng vé) của một đơn vị trong một ngày:
/// GioiHan = FLOOR(quân số × tỷ lệ vé theo năm học / 100).
/// </summary>
public sealed record ChiTieuVe(int QuanSo, byte NamThu, decimal TyLe, int GioiHan, int DaDung)
{
    public int ConLai => Math.Max(0, GioiHan - DaDung);
}

/// <summary>Định mức vé của đại đội so với số vé đang có trong GIAYRAVAO.</summary>
public sealed record DinhMucVe(string MaDaiDoi, string TenDaiDoi, int QuanSo, byte NamThu, decimal TyLe, int DinhMuc, int HienCo, int TrongTu, int DangCap)
{
    public int ConThieu => Math.Max(0, DinhMuc - HienCo);
}

/// <summary>Kết quả kiểm tra điều kiện một đăng ký: lỗi chặn ghi và cảnh báo cần xác nhận.</summary>
public sealed record KiemTraDangKy(IReadOnlyList<string> Loi, IReadOnlyList<string> CanhBao);
