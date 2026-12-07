using MTAAccess.Web.Models.NghiepVu;

namespace MTAAccess.Web.Services.Interfaces;

/// <summary>
/// Quy tắc nghiệp vụ dùng chung cho đơn (M04), xét duyệt (M05, M07), phát vé (M08) và hỗ trợ ra quyết định (M13):
/// khung giờ, tỷ lệ vé theo năm học (cấu hình QuyDinh), chỉ tiêu lớp theo ngày, giới hạn tranh thủ, trùng thời gian, vi phạm.
/// </summary>
public interface IQuyTacService
{
    Extensions.QuyDinh QuyDinh { get; }
    Task<IReadOnlyDictionary<string, int>> ThamSoAsync();
    Task<int> SoViPhamTrongAsync(string maHv, int soNgay, DateTime moc, string? tenViPham = null);
    /// <summary>Năm học thứ mấy (lên năm vào tháng 8). 0 nếu chưa khai báo năm nhập học.</summary>
    byte NamThu(int? namNhapHoc, DateTime ngay);
    Task<decimal> TyLeVeAsync(byte namThu);
    /// <summary>Chỉ tiêu ra ngoài trong một ngày của lớp: FLOOR(quân số lớp × tỷ lệ).</summary>
    Task<ChiTieuVe> ChiTieuLopAsync(string maLop, DateOnly ngay, string? truMaDk = null);
    /// <summary>Định mức vé của đại đội: FLOOR(quân số đại đội × tỷ lệ), so với số vé đang có.</summary>
    Task<DinhMucVe> DinhMucVeAsync(string maDaiDoi);
    /// <summary>Khung giờ áp dụng cho lớp: giờ riêng của đại đội nếu có, không thì giờ của Học viện.</summary>
    Task<KhungGio?> KhungGioAsync(string maLop, LoaiDon loai, byte thu);
    Task<DangKy?> TrungThoiGianAsync(DangKy dk);
    Task<KiemTraDangKy> KiemTraAsync(DangKy dk);
    Task<DeXuat> DeXuatAsync(DangKy dk);
    Task<Dictionary<string, DeXuat>> DeXuatNhieuAsync(IEnumerable<DangKy> dks);
}
