namespace MTAAccess.Web.Extensions;

/// <summary>Cấu hình đọc từ appsettings.json (mục "HeThong"). Không chứa mật khẩu CSDL hay khóa bí mật.</summary>
public sealed class CauHinhHeThong
{
    public const string Muc = "HeThong";

    /// <summary>"Demo" (SQLite cục bộ, không cần SQL Server) hoặc "SqlServer".</summary>
    public string CheDoDuLieu { get; set; } = CheDo.Demo;

    /// <summary>Tự tạo dữ liệu giả lập khi CSDL còn rỗng.</summary>
    public bool TuDongTaoDuLieuMau { get; set; } = true;

    /// <summary>Mật khẩu chung của các tài khoản mẫu. Để trống thì tài khoản mẫu chưa đăng nhập được cho đến khi quản trị đặt mật khẩu.</summary>
    public string MatKhauMau { get; set; } = string.Empty;

    public string ThuMucSaoLuu { get; set; } = "App_Data/SaoLuu";
    public int SoBanSaoLuuToiDa { get; set; } = 20;

    /// <summary>
    /// Địa chỉ API danh mục tỉnh, thành phố (trả JSON mảng có trường mã và tên). Để trống thì dùng danh sách dự phòng có sẵn
    /// trong chương trình (34 tỉnh, thành phố sau sắp xếp năm 2025), nên bản demo không cần Internet.
    /// </summary>
    public string ApiTinhThanh { get; set; } = string.Empty;

    /// <summary>Bật chuyển hướng HTTPS và HSTS khi triển khai có chứng chỉ.</summary>
    public bool BatBuocHttps { get; set; }

    public static class CheDo
    {
        public const string Demo = "Demo";
        public const string SqlServer = "SqlServer";
    }
}
