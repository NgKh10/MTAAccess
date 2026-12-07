using MTAAccess.Web.Models.NghiepVu;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Services.Interfaces;

/// <summary>M10. Quản lý lịch sử: tra cứu, lọc, phân trang, xuất CSV lịch sử ra vào; hồ sơ học viên.</summary>
public interface ILichSuService
{
    Task<LichSuIndexViewModel> TimKiemAsync(LichSuLocViewModel loc);
    Task<byte[]> XuatCsvAsync(LichSuLocViewModel loc);
    Task<HoSoHocVienViewModel?> HoSoHocVienAsync(string maHv);
    Task<TraCuuViewModel> TraCuuAsync(string? tuKhoa);
}

/// <summary>M11. Quản lý vi phạm và sai lệch giữa kế hoạch được duyệt và thực tế tại cổng.</summary>
public interface IViPhamService
{
    Task<ViPhamIndexViewModel> TrangAsync(string? tab, ViPhamLocViewModel loc);
    Task<ViPhamFormViewModel> FormAsync(string? maHv, string? tenViPham);
    Task NapLuaChonAsync(ViPhamFormViewModel vm);
    Task<KetQua> GhiAsync(ViPhamFormViewModel vm);
    Task<IReadOnlyList<DongSaiLech>> SaiLechAsync(int soNgay = 14);
}
