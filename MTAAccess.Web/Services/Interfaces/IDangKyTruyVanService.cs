using MTAAccess.Web.Models.NghiepVu;

namespace MTAAccess.Web.Services.Interfaces;

/// <summary>
/// Đọc đơn từ ba bảng RANGOAI, TRANHTHU, CT_THINGOAINGU (kèm CAPPHATGIAY, LUOTRAVAO) về dạng chung DangKy và tính trạng thái,
/// có áp dụng phạm vi dữ liệu của người dùng; ghi quyết định duyệt vào đúng cột ký của bảng gốc.
/// </summary>
public interface IDangKyTruyVanService
{
    DateTime Now { get; }
    /// <summary>Các đơn của học viên thuộc các lớp trong phạm vi quản lý của người dùng hiện tại.</summary>
    Task<List<DangKyInfo>> TrongPhamViAsync(Func<DangKy, bool>? loc = null);
    /// <summary>Không giới hạn phạm vi (dùng cho kiểm tra quy tắc và cổng Học viện).</summary>
    Task<List<DangKyInfo>> TatCaAsync(Func<DangKy, bool>? loc = null);
    Task<DangKyInfo?> MotAsync(string? maDk, bool kiemTraPhamVi = true);
    DangKyInfo Tinh(DangKy dk);
    /// <summary>Điền lý do không duyệt (từ nhật ký) cho các đơn bị từ chối.</summary>
    Task NapLyDoTuChoiAsync(IEnumerable<DangKyInfo> ds);
    /// <summary>Ghi chữ ký và trạng thái duyệt mới vào bảng gốc (chưa lưu; người gọi SaveChanges).</summary>
    Task GhiDuyetAsync(DangKy dk, CapDonVi cap, string nguoiKy, TrangThaiDuyet trangThaiMoi);
}
