namespace MTAAccess.Web.Helpers;

/// <summary>Văn bản hiển thị cho các giá trị mã hóa trong CSDL.</summary>
public static class HienThi
{
    public static string Ten(this CapDonVi c) => c switch
    {
        CapDonVi.Lop => "Lớp",
        CapDonVi.DaiDoi => "Đại đội",
        CapDonVi.TieuDoan => "Tiểu đoàn",
        CapDonVi.HocVien => "Học viện",
        CapDonVi.CoQuan => "Cơ quan, vệ binh",
        _ => c.ToString()
    };

    public static string Ten(this LoaiDon l) => l switch
    {
        LoaiDon.RaNgoai => "Ra ngoài",
        LoaiDon.TranhThu => "Tranh thủ",
        LoaiDon.ThiNgoaiNgu => "Thi ngoại ngữ",
        _ => l.ToString()
    };

    public static string Ten(this TrangThaiTichKe t) => t switch
    {
        TrangThaiTichKe.Con => "Còn",
        TrangThaiTichKe.DangGiuOCong => "Đang giữ ở cổng",
        TrangThaiTichKe.Mat => "Mất",
        _ => t.ToString()
    };

    public static string Ten(this HuongRaVao h) => h switch
    {
        HuongRaVao.Ra => "Ra cổng",
        HuongRaVao.Vao => "Vào cổng",
        _ => "Có mặt ở đại đội"
    };

    public static string Ten(this TrangThaiDuyet t) => t switch
    {
        TrangThaiDuyet.Nhap => "Nháp",
        TrangThaiDuyet.ChoDaiDoi => "Chờ Đại đội",
        TrangThaiDuyet.ChoTieuDoan => "Chờ Tiểu đoàn",
        TrangThaiDuyet.ChoHocVien => "Chờ Học viện",
        TrangThaiDuyet.DaDuyet => "Đã duyệt",
        _ => "Không duyệt"
    };

    public static string Css(this TrangThaiDuyet t) => t switch
    {
        TrangThaiDuyet.Nhap => "st-off",
        TrangThaiDuyet.DaDuyet => "st-ok",
        TrangThaiDuyet.KhongDuyet => "st-err",
        _ => "st-wait"
    };

    /// <summary>Trạng thái chờ duyệt của cấp kế tiếp.</summary>
    public static TrangThaiDuyet ChoDuyetCap(CapDonVi cap) => cap switch
    {
        CapDonVi.TieuDoan => TrangThaiDuyet.ChoTieuDoan,
        CapDonVi.HocVien => TrangThaiDuyet.ChoHocVien,
        _ => TrangThaiDuyet.ChoDaiDoi
    };

    public static string Ten(this KhuVuc k) => k == KhuVuc.MienBac ? "Miền Bắc" : "Miền Nam";

    public static string Ten(this TrangThaiGiay t) => t switch
    {
        TrangThaiGiay.TrongKho => "Trong tủ",
        TrangThaiGiay.DangCap => "Đang cấp",
        TrangThaiGiay.Mat => "Mất",
        TrangThaiGiay.Huy => "Hủy",
        _ => t.ToString()
    };

    public static string Ten(this MucDoViPham m) => m switch
    {
        MucDoViPham.Nhe => "Nhẹ",
        MucDoViPham.TrungBinh => "Trung bình",
        MucDoViPham.NghiemTrong => "Nghiêm trọng",
        _ => m.ToString()
    };

    public static string Ten(this TrangThaiDangKy t) => t switch
    {
        TrangThaiDangKy.Nhap => "Nháp",
        TrangThaiDangKy.ChoDaiDoi => "Chờ Đại đội xét duyệt",
        TrangThaiDangKy.ChoTieuDoan => "Chờ Tiểu đoàn phê duyệt",
        TrangThaiDangKy.ChoHocVien => "Chờ Học viện phê duyệt",
        TrangThaiDangKy.KhongDuyet => "Không duyệt",
        TrangThaiDangKy.DaDuyet => "Đã duyệt, chưa phát vé",
        TrangThaiDangKy.DaCapGiay => "Đã phát vé, chưa ra cổng",
        TrangThaiDangKy.DangONgoai => "Đang ở ngoài",
        TrangThaiDangKy.QuaGio => "Quá giờ, chưa có mặt",
        TrangThaiDangKy.KhongRa => "Không ra cổng",
        TrangThaiDangKy.DaVaoChuaCoMat => "Đã vào cổng, chưa có mặt ở đại đội",
        TrangThaiDangKy.HoanThanh => "Hoàn thành",
        _ => t.ToString()
    };

    public static string Css(this TrangThaiDangKy t) => t switch
    {
        TrangThaiDangKy.Nhap => "st-off",
        TrangThaiDangKy.ChoDaiDoi or TrangThaiDangKy.ChoTieuDoan or TrangThaiDangKy.ChoHocVien => "st-wait",
        TrangThaiDangKy.DaDuyet or TrangThaiDangKy.DaVaoChuaCoMat => "st-wait",
        TrangThaiDangKy.KhongDuyet or TrangThaiDangKy.QuaGio or TrangThaiDangKy.KhongRa => "st-err",
        TrangThaiDangKy.HoanThanh => "st-ok",
        _ => string.Empty
    };

    public static bool LaChoDuyet(this TrangThaiDangKy t) => t is TrangThaiDangKy.ChoDaiDoi or TrangThaiDangKy.ChoTieuDoan or TrangThaiDangKy.ChoHocVien;

    public static TrangThaiDangKy ChoCap(CapDonVi cap) => cap switch
    {
        CapDonVi.TieuDoan => TrangThaiDangKy.ChoTieuDoan,
        CapDonVi.HocVien => TrangThaiDangKy.ChoHocVien,
        _ => TrangThaiDangKy.ChoDaiDoi
    };

    public static string GioPhut(TimeOnly? t) => t?.ToString("HH:mm") ?? string.Empty;
}
