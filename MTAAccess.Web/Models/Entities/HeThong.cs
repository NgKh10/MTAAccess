namespace MTAAccess.Web.Models.Entities;

/// <summary>Bảng NHOMND: nhóm người dùng (nhóm quyền).</summary>
public class NhomQuyen
{
    /// <summary>ma_nhom.</summary>
    public byte MaNhom { get; set; }
    /// <summary>ten_nhom.</summary>
    public string TenNhom { get; set; } = string.Empty;
    /// <summary>mota.</summary>
    public string? MoTa { get; set; }

    public ICollection<PhanQuyen> PhanQuyens { get; set; } = new List<PhanQuyen>();
}

/// <summary>
/// Bảng QUYEN: quyền trên một chức năng. Mỗi mô đun có hai quyền: xem (ma_quyen = mã mô đun, ví dụ M05)
/// và cập nhật (mã mô đun thêm chữ C, ví dụ M05C).
/// </summary>
public class Quyen
{
    /// <summary>ma_quyen.</summary>
    public string MaQuyen { get; set; } = string.Empty;
    /// <summary>ten_quyen.</summary>
    public string TenQuyen { get; set; } = string.Empty;
    /// <summary>mota.</summary>
    public string? MoTa { get; set; }

    public const string HauToCapNhat = "C";

    public static string MaXem(string maMoDun) => maMoDun;
    public static string MaCapNhat(string maMoDun) => maMoDun + HauToCapNhat;
}

/// <summary>Bảng PHANQUYEN: nhóm người dùng được cấp quyền nào (ma_quyen, ma_nhom).</summary>
public class PhanQuyen
{
    /// <summary>ma_quyen.</summary>
    public string MaQuyen { get; set; } = string.Empty;
    /// <summary>ma_nhom.</summary>
    public byte MaNhom { get; set; }

    public NhomQuyen? NhomQuyen { get; set; }
    public Quyen? Quyen { get; set; }
}

/// <summary>Bảng NHATKYHD: nhật ký hoạt động, chỉ thêm không sửa, có mã kiểm tra (chuỗi băm nối tiếp).</summary>
public class NhatKy
{
    /// <summary>ma_nk.</summary>
    public long MaNk { get; set; }
    /// <summary>ma_nd: người dùng thực hiện (rỗng nếu là hệ thống hoặc đăng nhập sai tên).</summary>
    public int? MaNd { get; set; }
    /// <summary>thoigian.</summary>
    public DateTime Tg { get; set; }
    /// <summary>hanhdong.</summary>
    public string HanhDong { get; set; } = string.Empty;
    /// <summary>ten_bang.</summary>
    public string BangTacDong { get; set; } = string.Empty;
    /// <summary>ma_banghi.</summary>
    public string? KhoaBanGhi { get; set; }
    /// <summary>giatri_cu.</summary>
    public string? GiaTriCu { get; set; }
    /// <summary>giatri_moi (lý do, nếu có, được ghi kèm trong giá trị mới).</summary>
    public string? GiaTriMoi { get; set; }
    /// <summary>ma_kiemtra.</summary>
    public byte[] MaBamNoiTiep { get; set; } = Array.Empty<byte>();

    public NguoiDung? NguoiDung { get; set; }
}

/// <summary>Bảng LSDANGNHAP: lịch sử đăng nhập, đăng xuất của người dùng.</summary>
public class LichSuDangNhap
{
    /// <summary>ma_lsdn.</summary>
    public long MaLsdn { get; set; }
    /// <summary>thoigiandangnhap.</summary>
    public DateTime TgDangNhap { get; set; }
    /// <summary>thoigiandangxuat.</summary>
    public DateTime? TgDangXuat { get; set; }
    /// <summary>ma_nd.</summary>
    public int MaNd { get; set; }

    public NguoiDung? NguoiDung { get; set; }
}
