namespace MTAAccess.Web.Extensions;

/// <summary>
/// Quy định nghiệp vụ đọc từ appsettings.json (mục "QuyDinh"). ERD của đề tài không có bảng cho các quy định này
/// nên chúng là cấu hình của chương trình: tỷ lệ vé theo năm học, năm nhập học của đại đội, lớp, khung giờ ra vào,
/// ngưỡng của mô đun hỗ trợ ra quyết định. Quản trị viên sửa file cấu hình rồi khởi động lại chương trình.
/// </summary>
public sealed class QuyDinh
{
    public const string Muc = "QuyDinh";

    /// <summary>Tháng lớp lên năm học mới.</summary>
    public int ThangLenNam { get; set; } = 8;

    /// <summary>Tỷ lệ vé (%) trên quân số theo năm học thứ mấy. Năm 1 ngoài phạm vi đề tài.</summary>
    public Dictionary<string, decimal> TyLeVe { get; set; } = new();

    /// <summary>Năm nhập học theo mã đơn vị (đại đội hoặc lớp). Lớp không khai báo thì lấy theo đại đội.</summary>
    public Dictionary<string, int> NamNhapHoc { get; set; } = new();

    /// <summary>Khung giờ. Dòng không có MaDv là giờ của Học viện; dòng có MaDv là giờ riêng (chặt hơn) của đại đội.</summary>
    public List<KhungGioCauHinh> KhungGio { get; set; } = new();

    /// <summary>Ngưỡng cảnh báo, đề xuất (khóa trong MaThamSo).</summary>
    public Dictionary<string, int> ThamSo { get; set; } = new();

    public decimal TyLeCua(byte namThu) => TyLeVe.TryGetValue(namThu.ToString(), out var t) ? t : 0m;

    public IReadOnlyList<KhungGio> CacKhungGio() => KhungGio.Select(k => new KhungGio
    {
        MaDv = string.IsNullOrWhiteSpace(k.MaDv) ? null : k.MaDv,
        LoaiDon = k.LoaiDon,
        Thu = k.Thu,
        GioRa = TimeOnly.Parse(k.GioRa),
        GioVao = TimeOnly.Parse(k.GioVao)
    }).ToList();

    /// <summary>Giá trị mặc định khi file cấu hình thiếu mục QuyDinh (bằng với appsettings.json).</summary>
    public static QuyDinh MacDinh()
    {
        var q = new QuyDinh
        {
            TyLeVe = new() { ["2"] = 30, ["3"] = 35, ["4"] = 40, ["5"] = 40 },
            ThamSo = new()
            {
                [MaThamSo.SoViPham30Ngay] = 2, [MaThamSo.SoLanVeMuon60Ngay] = 2, [MaThamSo.TonGiayToiThieu] = 3,
                [MaThamSo.TyLeVeMuonCanhBao] = 10, [MaThamSo.TuDongSaoLuu] = 1
            }
        };
        for (byte thu = 2; thu <= 6; thu++)
        {
            q.KhungGio.Add(new KhungGioCauHinh { LoaiDon = LoaiDon.RaNgoai, Thu = thu, GioRa = "17:00", GioVao = "21:00" });
        }
        q.KhungGio.Add(new KhungGioCauHinh { LoaiDon = LoaiDon.RaNgoai, Thu = 7, GioRa = "07:00", GioVao = "21:00" });
        q.KhungGio.Add(new KhungGioCauHinh { LoaiDon = LoaiDon.RaNgoai, Thu = 8, GioRa = "07:00", GioVao = "20:30" });
        q.KhungGio.Add(new KhungGioCauHinh { LoaiDon = LoaiDon.TranhThu, Thu = 6, GioRa = "16:30", GioVao = "21:00" });
        q.KhungGio.Add(new KhungGioCauHinh { LoaiDon = LoaiDon.TranhThu, Thu = 7, GioRa = "07:00", GioVao = "21:00" });
        q.KhungGio.Add(new KhungGioCauHinh { LoaiDon = LoaiDon.TranhThu, Thu = 8, GioRa = "07:00", GioVao = "18:00" });
        return q;
    }
}

public sealed class KhungGioCauHinh
{
    public string? MaDv { get; set; }
    public LoaiDon LoaiDon { get; set; }
    public byte Thu { get; set; }
    public string GioRa { get; set; } = "00:00";
    public string GioVao { get; set; } = "23:59";
}
