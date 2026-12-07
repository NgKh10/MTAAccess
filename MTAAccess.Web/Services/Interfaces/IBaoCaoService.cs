using MTAAccess.Web.Models.NghiepVu;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Services.Interfaces;

/// <summary>M12. Thống kê, báo cáo: tổng hợp theo đơn vị, theo loại, học viên vi phạm, sử dụng giấy tờ.</summary>
public interface IBaoCaoService
{
    Task<BaoCaoViewModel> LapAsync(string tab, DateOnly? tuNgay, DateOnly? denNgay, bool ghiNhatKyIn = false);
    Task<(byte[] Noi, string TenTep)> XuatCsvAsync(string tab, DateOnly? tuNgay, DateOnly? denNgay);
}

/// <summary>M13. Hỗ trợ ra quyết định.</summary>
public interface IDieuHanhService
{
    Task<DieuHanhViewModel> TongQuanAsync();
    Task<KetQua> CapNhatThamSoAsync(IDictionary<string, int> giaTri);
}

/// <summary>Trang làm việc và số đếm trên menu.</summary>
public interface IDashboardService
{
    Task<DashboardViewModel> TrangLamViecAsync();
    Task<IReadOnlyDictionary<string, int>> DemTrenMenuAsync();
}
