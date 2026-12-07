namespace MTAAccess.Web.Models.Enums;

/// <summary>DONVI.cap_donvi (cũng dùng làm cấp duyệt): 1 lớp, 2 đại đội, 3 tiểu đoàn, 4 Học viện, 5 vệ binh/cơ quan.</summary>
public enum CapDonVi : byte
{
    Lop = 1,
    DaiDoi = 2,
    TieuDoan = 3,
    HocVien = 4,
    CoQuan = 5
}

/// <summary>Loại đơn theo bảng lưu: 1 RANGOAI, 2 TRANHTHU, 3 CT_THINGOAINGU.</summary>
public enum LoaiDon : byte
{
    RaNgoai = 1,
    TranhThu = 2,
    ThiNgoaiNgu = 3
}

/// <summary>RANGOAI.loai_rangoai: 1 ngày nghỉ cuối tuần, 2 giờ nghỉ ngày hành chính.</summary>
public enum LoaiRaNgoaiMa : byte
{
    NgayNghi = 1,
    GioNghi = 2
}

/// <summary>RANGOAI, TRANHTHU, THINGOAINGU.trangthai_duyet: 0 nháp (lớp chưa gửi), 1 chờ đại đội, 2 chờ tiểu đoàn, 3 chờ Học viện, 4 đã duyệt, 5 không duyệt.</summary>
public enum TrangThaiDuyet : byte
{
    Nhap = 0,
    ChoDaiDoi = 1,
    ChoTieuDoan = 2,
    ChoHocVien = 3,
    DaDuyet = 4,
    KhongDuyet = 5
}

/// <summary>GIAYRAVAO.loaigiay: 1 vé ra vào của đại đội.</summary>
public enum LoaiGiay : byte
{
    VeRaVao = 1
}

/// <summary>GIAYRAVAO.trangthai_tichke: 0 còn, 1 đang giữ ở cổng, 2 mất.</summary>
public enum TrangThaiTichKe : byte
{
    Con = 0,
    DangGiuOCong = 1,
    Mat = 2
}

/// <summary>Khu vực của tranh thủ, suy ra từ tỉnh ghi trong TRANHTHU.diadiem_tt: 1 miền Bắc (từ Huế trở ra), 2 miền Nam (từ Đà Nẵng trở vào).</summary>
public enum KhuVuc : byte
{
    MienBac = 1,
    MienNam = 2
}

/// <summary>GIAYRAVAO.trangthai_giay: 0 trong tủ, 1 đang cấp, 2 mất, 3 hủy.</summary>
public enum TrangThaiGiay : byte
{
    TrongKho = 0,
    DangCap = 1,
    Mat = 2,
    Huy = 3
}

/// <summary>Kết quả duyệt của một cấp: 1 đồng ý, 0 từ chối.</summary>
public enum KetQuaDuyet : byte
{
    TuChoi = 0,
    DongY = 1
}

/// <summary>LUOTRAVAO.huongdi: 1 ra cổng, 2 vào cổng, 3 có mặt ở đại đội.</summary>
public enum HuongRaVao : byte
{
    Ra = 1,
    Vao = 2,
    CoMat = 3
}

/// <summary>VIPHAM.mucdo.</summary>
public enum MucDoViPham : byte
{
    Nhe = 1,
    TrungBinh = 2,
    NghiemTrong = 3
}

/// <summary>NHOMND.ma_nhom: nhóm của người dùng (tài khoản đơn vị).</summary>
public enum NhomQuyenMa : byte
{
    QuanTri = 1,
    Lop = 2,
    DaiDoi = 3,
    TieuDoan = 4,
    HocVien = 5,
    VeBinh = 6
}

/// <summary>Mức quyền suy ra từ PHANQUYEN: có quyền mã mô đun là xem, có quyền mã mô đun + C là cập nhật.</summary>
public enum MucQuyen
{
    Khong = 0,
    Xem = 1,
    CapNhat = 2
}

/// <summary>Trạng thái của một đăng ký. Không lưu trong CSDL mà tính từ trangthai_duyet, CAPPHATGIAY và LUOTRAVAO.</summary>
public enum TrangThaiDangKy
{
    Nhap,
    ChoDaiDoi,
    ChoTieuDoan,
    ChoHocVien,
    KhongDuyet,
    DaDuyet,
    DaCapGiay,
    DangONgoai,
    QuaGio,
    KhongRa,
    DaVaoChuaCoMat,
    HoanThanh
}
