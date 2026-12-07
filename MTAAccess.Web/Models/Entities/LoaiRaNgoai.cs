namespace MTAAccess.Web.Models.Entities;

/// <summary>
/// Danh mục cố định các loại đơn theo nghiệp vụ (không lưu thành bảng). Số cấp duyệt: ra ngoài đến đại đội,
/// tranh thủ miền Bắc đến tiểu đoàn, tranh thủ miền Nam và thi ngoại ngữ đến Học viện.
/// Giờ ra, giờ vào lấy ở cấu hình QuyDinh:KhungGio.
/// </summary>
public sealed record LoaiRaNgoai(string MaLoai, string TenLoai, LoaiDon LoaiDon, CapDonVi CapDuyet, byte? GioiHanThang)
{
    public static readonly IReadOnlyList<LoaiRaNgoai> TatCa = new[]
    {
        new LoaiRaNgoai(MaLoaiRaNgoai.NgayNghi, "Ra ngoài ngày nghỉ, cuối tuần", LoaiDon.RaNgoai, CapDonVi.DaiDoi, null),
        new LoaiRaNgoai(MaLoaiRaNgoai.GioNghi, "Ra ngoài giờ nghỉ ngày hành chính", LoaiDon.RaNgoai, CapDonVi.DaiDoi, null),
        new LoaiRaNgoai(MaLoaiRaNgoai.TranhThuBac, "Tranh thủ miền Bắc", LoaiDon.TranhThu, CapDonVi.TieuDoan, 1),
        new LoaiRaNgoai(MaLoaiRaNgoai.TranhThuNam, "Tranh thủ miền Nam", LoaiDon.TranhThu, CapDonVi.HocVien, 1),
        new LoaiRaNgoai(MaLoaiRaNgoai.NgoaiNgu, "Ra ngoài giờ hành chính thi ngoại ngữ", LoaiDon.ThiNgoaiNgu, CapDonVi.HocVien, null)
    };

    public static LoaiRaNgoai Lay(string maLoai) => TatCa.FirstOrDefault(l => l.MaLoai == maLoai)
        ?? throw new ArgumentException("Loại ra ngoài không hợp lệ: " + maLoai, nameof(maLoai));

    public static bool CoMa(string? maLoai) => TatCa.Any(l => l.MaLoai == maLoai);
}
