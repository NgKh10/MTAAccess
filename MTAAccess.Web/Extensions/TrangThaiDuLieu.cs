namespace MTAAccess.Web.Extensions;

/// <summary>Chế độ dữ liệu thực tế đang dùng sau khi khởi động (hiển thị ở thanh trạng thái và trang Sao lưu).</summary>
public sealed class TrangThaiDuLieu
{
    public TrangThaiDuLieu(string cheDo, string? ghiChu)
    {
        CheDo = cheDo;
        GhiChu = ghiChu;
    }

    public string CheDo { get; }
    public string? GhiChu { get; }
    public bool LaDemo => CheDo == CauHinhHeThong.CheDo.Demo;
}
