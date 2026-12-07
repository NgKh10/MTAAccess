namespace MTAAccess.Web.Services.Interfaces;

/// <summary>Đọc ma trận phân quyền (có bộ nhớ đệm) để kiểm tra quyền và dựng menu.</summary>
public interface IPhanQuyenService
{
    Task<MucQuyen> MucQuyenAsync(byte maNhom, string maMoDun);
    Task<MucQuyen> MucQuyenCuaToiAsync(string maMoDun);
    Task<bool> DuocXemAsync(string maMoDun);
    Task<bool> DuocCapNhatAsync(string maMoDun);
    void XoaBoNhoDem();
}
