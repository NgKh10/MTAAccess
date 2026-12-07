using MTAAccess.Web.Models.NghiepVu;

namespace MTAAccess.Web.Services.Implementations;

/// <summary>
/// Tính trạng thái của một đơn từ trangthai_duyet (RANGOAI, TRANHTHU, THINGOAINGU), CAPPHATGIAY và LUOTRAVAO.
/// Giờ về do đại đội kiểm soát: đơn chỉ hoàn thành khi có lượt "có mặt ở đại đội".
/// </summary>
public static class TrangThaiDangKyCalculator
{
    public static DangKyInfo Tinh(DangKy dk, DateTime now)
    {
        var loai = dk.LoaiRaNgoai;
        var pds = dk.PheDuyets;
        var r = new DangKyInfo { DangKy = dk, Loai = loai, HocVien = dk.HocVien!, PheDuyets = pds };

        switch (dk.TrangThaiDuyet)
        {
            case TrangThaiDuyet.Nhap:
                r.TrangThai = TrangThaiDangKy.Nhap;
                return r;
            case TrangThaiDuyet.KhongDuyet:
                r.TrangThai = TrangThaiDangKy.KhongDuyet;
                return r;
            case TrangThaiDuyet.ChoDaiDoi:
            case TrangThaiDuyet.ChoTieuDoan:
            case TrangThaiDuyet.ChoHocVien:
                var ke = dk.TrangThaiDuyet switch
                {
                    TrangThaiDuyet.ChoDaiDoi => CapDonVi.DaiDoi,
                    TrangThaiDuyet.ChoTieuDoan => CapDonVi.TieuDoan,
                    _ => CapDonVi.HocVien
                };
                r.CapKeTiep = ke;
                r.TrangThai = HienThi.ChoCap(ke);
                return r;
        }

        r.QuyetDinh = pds.Count > 0 ? pds[^1] : new PheDuyet(loai.CapDuyet, string.Empty, KetQuaDuyet.DongY);
        r.CapGiay = dk.CapGiays.OrderByDescending(c => c.MaLanCap).FirstOrDefault();
        r.Ra = dk.LuotRaVaos.FirstOrDefault(l => l.Huong == HuongRaVao.Ra);
        r.Vao = dk.LuotRaVaos.FirstOrDefault(l => l.Huong == HuongRaVao.Vao);
        var coMat = dk.LuotCoMat;
        if (coMat != null)
        {
            r.PhutMuon = coMat.SoPhutMuon ?? (coMat.TgGhi > dk.TgVe ? ThoiGian.SoPhut(dk.TgVe, coMat.TgGhi) : 0);
            r.TrangThai = TrangThaiDangKy.HoanThanh;
        }
        else if (r.DungVe && r.CapGiay == null)
        {
            r.TrangThai = TrangThaiDangKy.DaDuyet;
        }
        else if (r.Ra == null)
        {
            r.TrangThai = r.CapGiay?.TgThu != null || now > dk.TgVe ? TrangThaiDangKy.KhongRa : TrangThaiDangKy.DaCapGiay;
        }
        else if (r.Vao == null)
        {
            if (now > dk.TgVe)
            {
                r.TrangThai = TrangThaiDangKy.QuaGio;
                r.PhutQuaGio = ThoiGian.SoPhut(dk.TgVe, now);
            }
            else
            {
                r.TrangThai = TrangThaiDangKy.DangONgoai;
            }
        }
        else
        {
            r.TrangThai = TrangThaiDangKy.DaVaoChuaCoMat;
        }
        return r;
    }
}
