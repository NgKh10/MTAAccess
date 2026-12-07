using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MTAAccess.Web.Data.Configurations;

// Nhóm bảng nghiệp vụ theo ERD của nhóm: RANGOAI, TRANHTHU, THINGOAINGU, CT_THINGOAINGU, GIAYRAVAO, CAPPHATGIAY, LUOTRAVAO, VIPHAM.

internal static class CotDuyet
{
    public const string CheckTrangThai = "trangthai_duyet BETWEEN 0 AND 5";
}

public class RaNgoaiConfiguration : IEntityTypeConfiguration<RaNgoai>
{
    public void Configure(EntityTypeBuilder<RaNgoai> b)
    {
        b.ToTable("RANGOAI", t =>
        {
            t.HasCheckConstraint("ck_rangoai_loai_rangoai", "loai_rangoai IN (1, 2)");
            t.HasCheckConstraint("ck_rangoai_thoigian", "thoigian_vao > thoigian_ra");
            t.HasCheckConstraint("ck_rangoai_trangthai_duyet", CotDuyet.CheckTrangThai);
        });
        b.HasKey(x => x.MaRaNgoai);
        b.Property(x => x.MaRaNgoai).HasColumnName("ma_rangoai").UseIdentityColumn();
        b.Property(x => x.MaHv).HasColumnName("ma_hv").HasColumnType("varchar(12)").HasMaxLength(12).IsRequired();
        b.Property(x => x.LoaiRaNgoai).HasColumnName("loai_rangoai").HasColumnType("tinyint");
        b.Property(x => x.NgayDk).HasColumnName("ngay_dk").HasColumnType("datetime");
        b.Property(x => x.TgRa).HasColumnName("thoigian_ra").HasColumnType("datetime");
        b.Property(x => x.TgVao).HasColumnName("thoigian_vao").HasColumnType("datetime");
        b.Property(x => x.DiaDiem).HasColumnName("diadiem_rn").HasColumnType("nvarchar(200)").HasMaxLength(200).IsRequired();
        b.Property(x => x.LyDo).HasColumnName("lydo_rn").HasColumnType("nvarchar(500)").HasMaxLength(500).IsRequired();
        b.Property(x => x.ChC).HasColumnName("ch_c").HasColumnType("nvarchar(50)").HasMaxLength(50);
        b.Property(x => x.ChTieuDoan).HasColumnName("ch_tieudoan").HasColumnType("nvarchar(50)").HasMaxLength(50);
        b.Property(x => x.TrangThaiDuyet).HasColumnName("trangthai_duyet").HasColumnType("tinyint");
        b.Property(x => x.MaNd).HasColumnName("ma_nd");
        b.Property(x => x.TenNd).HasColumnName("ten_nd").HasColumnType("nvarchar(50)").HasMaxLength(50).IsRequired();

        b.HasOne(x => x.HocVien).WithMany().HasForeignKey(x => x.MaHv).HasConstraintName("fk_rangoai_hocvien").OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.MaNd).HasConstraintName("fk_rangoai_nguoidung").OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.MaHv, x.TgRa }).HasDatabaseName("ix_rangoai_hocvien_thoigian_ra");
        b.HasIndex(x => x.TrangThaiDuyet).HasDatabaseName("ix_rangoai_trangthai_duyet");
    }
}

public class TranhThuConfiguration : IEntityTypeConfiguration<TranhThu>
{
    public void Configure(EntityTypeBuilder<TranhThu> b)
    {
        b.ToTable("TRANHTHU", t =>
        {
            t.HasCheckConstraint("ck_tranhthu_thoigian", "thoigian_traphep > thoigian_nghi");
            t.HasCheckConstraint("ck_tranhthu_trangthai_duyet", CotDuyet.CheckTrangThai);
        });
        b.HasKey(x => x.SoGiayNp);
        b.Property(x => x.SoGiayNp).HasColumnName("so_giaynp").HasColumnType("varchar(15)").HasMaxLength(15);
        b.Property(x => x.MaHv).HasColumnName("ma_hv").HasColumnType("varchar(12)").HasMaxLength(12).IsRequired();
        b.Property(x => x.NgayLap).HasColumnName("ngaylap").HasColumnType("datetime");
        b.Property(x => x.TgNghi).HasColumnName("thoigian_nghi").HasColumnType("datetime");
        b.Property(x => x.TgTraPhep).HasColumnName("thoigian_traphep").HasColumnType("datetime");
        b.Property(x => x.DiaDiem).HasColumnName("diadiem_tt").HasColumnType("nvarchar(200)").HasMaxLength(200).IsRequired();
        b.Property(x => x.LyDo).HasColumnName("lydo_tt").HasColumnType("nvarchar(500)").HasMaxLength(500).IsRequired();
        b.Property(x => x.ChPheDuyet).HasColumnName("ch_pheduyet").HasColumnType("nvarchar(50)").HasMaxLength(50);
        b.Property(x => x.ChD).HasColumnName("ch_d").HasColumnType("nvarchar(50)").HasMaxLength(50);
        b.Property(x => x.ThuTruongHv).HasColumnName("thutruong_hv").HasColumnType("nvarchar(50)").HasMaxLength(50);
        b.Property(x => x.TrangThaiDuyet).HasColumnName("trangthai_duyet").HasColumnType("tinyint");
        b.Property(x => x.MaNd).HasColumnName("ma_nd");
        b.Property(x => x.TenNd).HasColumnName("ten_nd").HasColumnType("nvarchar(50)").HasMaxLength(50).IsRequired();

        b.HasOne(x => x.HocVien).WithMany().HasForeignKey(x => x.MaHv).HasConstraintName("fk_tranhthu_hocvien").OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.MaNd).HasConstraintName("fk_tranhthu_nguoidung").OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.MaHv, x.TgNghi }).HasDatabaseName("ix_tranhthu_hocvien_thoigian_nghi");
    }
}

public class ThiNgoaiNguConfiguration : IEntityTypeConfiguration<ThiNgoaiNgu>
{
    public void Configure(EntityTypeBuilder<ThiNgoaiNgu> b)
    {
        b.ToTable("THINGOAINGU", t => t.HasCheckConstraint("ck_thingoaingu_trangthai_duyet", CotDuyet.CheckTrangThai));
        b.HasKey(x => x.SoCongVan);
        b.Property(x => x.SoCongVan).HasColumnName("so_congvan").HasColumnType("varchar(20)").HasMaxLength(20);
        b.Property(x => x.NgayQd).HasColumnName("ngay_qd").HasColumnType("date");
        b.Property(x => x.MaDvDeNghi).HasColumnName("donvi_denghi").HasColumnType("varchar(10)").HasMaxLength(10).IsRequired();
        b.Property(x => x.ChiHuyD).HasColumnName("chihuy_d").HasColumnType("nvarchar(50)").HasMaxLength(50);
        b.Property(x => x.ThuTruongHocVien).HasColumnName("thutruong_hocvien").HasColumnType("nvarchar(50)").HasMaxLength(50);
        b.Property(x => x.TrangThaiDuyet).HasColumnName("trangthai_duyet").HasColumnType("tinyint");
        b.Property(x => x.MaNd).HasColumnName("ma_nd");
        b.Property(x => x.TenNd).HasColumnName("ten_nd").HasColumnType("nvarchar(50)").HasMaxLength(50).IsRequired();

        b.HasOne(x => x.DonViDeNghi).WithMany().HasForeignKey(x => x.MaDvDeNghi).HasConstraintName("fk_thingoaingu_donvi").OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.MaNd).HasConstraintName("fk_thingoaingu_nguoidung").OnDelete(DeleteBehavior.Restrict);
    }
}

public class CtThiNgoaiNguConfiguration : IEntityTypeConfiguration<CtThiNgoaiNgu>
{
    public void Configure(EntityTypeBuilder<CtThiNgoaiNgu> b)
    {
        b.ToTable("CT_THINGOAINGU", t => t.HasCheckConstraint("ck_ct_thingoaingu_thoigian", "thoigian_ve > thoigian_di"));
        b.HasKey(x => new { x.SoCongVan, x.MaHv });
        b.Property(x => x.SoCongVan).HasColumnName("so_congvan").HasColumnType("varchar(20)").HasMaxLength(20);
        b.Property(x => x.MaHv).HasColumnName("ma_hv").HasColumnType("varchar(12)").HasMaxLength(12);
        b.Property(x => x.TgDi).HasColumnName("thoigian_di").HasColumnType("datetime");
        b.Property(x => x.TgVe).HasColumnName("thoigian_ve").HasColumnType("datetime");
        b.Property(x => x.DiaDiem).HasColumnName("diadiem").HasColumnType("nvarchar(200)").HasMaxLength(200).IsRequired();

        b.HasOne(x => x.CongVan).WithMany(x => x.ChiTiets).HasForeignKey(x => x.SoCongVan).HasConstraintName("fk_ct_thingoaingu_thingoaingu").OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.HocVien).WithMany().HasForeignKey(x => x.MaHv).HasConstraintName("fk_ct_thingoaingu_hocvien").OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => x.MaHv).HasDatabaseName("ix_ct_thingoaingu_ma_hv");
    }
}

public class GiayRaVaoConfiguration : IEntityTypeConfiguration<GiayRaVao>
{
    public void Configure(EntityTypeBuilder<GiayRaVao> b)
    {
        b.ToTable("GIAYRAVAO", t =>
        {
            t.HasCheckConstraint("ck_giayravao_loaigiay", "loaigiay = 1");
            t.HasCheckConstraint("ck_giayravao_trangthai_giay", "trangthai_giay BETWEEN 0 AND 3");
            t.HasCheckConstraint("ck_giayravao_trangthai_tichke", "trangthai_tichke BETWEEN 0 AND 2");
        });
        b.HasKey(x => x.SoGiay);
        b.Property(x => x.SoGiay).HasColumnName("so_giay").HasColumnType("varchar(12)").HasMaxLength(12);
        b.Property(x => x.LoaiGiay).HasColumnName("loaigiay").HasColumnType("tinyint");
        b.Property(x => x.MaDv).HasColumnName("donvi").HasColumnType("varchar(10)").HasMaxLength(10).IsRequired();
        b.Property(x => x.TrangThai).HasColumnName("trangthai_giay").HasColumnType("tinyint");
        b.Property(x => x.TrangThaiTichKe).HasColumnName("trangthai_tichke").HasColumnType("tinyint");
        b.HasOne(x => x.DonVi).WithMany().HasForeignKey(x => x.MaDv).HasConstraintName("fk_giayravao_donvi").OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.MaDv, x.TrangThai }).HasDatabaseName("ix_giayravao_donvi_trangthai");
    }
}

public class CapPhatGiayConfiguration : IEntityTypeConfiguration<CapPhatGiay>
{
    public void Configure(EntityTypeBuilder<CapPhatGiay> b)
    {
        b.ToTable("CAPPHATGIAY", t =>
        {
            t.HasCheckConstraint("ck_capphatgiay_thoigian_thu", "thoigian_thu IS NULL OR thoigian_thu >= thoigian_cap");
            // Mỗi lần cấp phục vụ đúng một đơn: ra ngoài hoặc tranh thủ.
            t.HasCheckConstraint("ck_capphatgiay_mot_don", "(ma_rangoai IS NULL AND so_giaynp IS NOT NULL) OR (ma_rangoai IS NOT NULL AND so_giaynp IS NULL)");
        });
        b.HasKey(x => x.MaLanCap);
        b.Property(x => x.MaLanCap).HasColumnName("ma_lancap").UseIdentityColumn();
        b.Property(x => x.SoGiay).HasColumnName("so_giay").HasColumnType("varchar(12)").HasMaxLength(12).IsRequired();
        b.Property(x => x.SoGiayNp).HasColumnName("so_giaynp").HasColumnType("varchar(15)").HasMaxLength(15);
        b.Property(x => x.MaRaNgoai).HasColumnName("ma_rangoai");
        b.Property(x => x.NguoiCap).HasColumnName("nguoicap").HasColumnType("nvarchar(50)").HasMaxLength(50).IsRequired();
        b.Property(x => x.TgCap).HasColumnName("thoigian_cap").HasColumnType("datetime");
        b.Property(x => x.TgThu).HasColumnName("thoigian_thu").HasColumnType("datetime");

        b.HasOne(x => x.GiayRaVao).WithMany(x => x.CapPhats).HasForeignKey(x => x.SoGiay).HasConstraintName("fk_capphatgiay_giayravao").OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.TranhThu).WithMany().HasForeignKey(x => x.SoGiayNp).HasConstraintName("fk_capphatgiay_tranhthu").OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.RaNgoai).WithMany().HasForeignKey(x => x.MaRaNgoai).HasConstraintName("fk_capphatgiay_rangoai").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => x.MaRaNgoai).HasDatabaseName("ix_capphatgiay_ma_rangoai");
        b.HasIndex(x => x.SoGiayNp).HasDatabaseName("ix_capphatgiay_so_giaynp");
        // Một vé không được có hai lần cấp cùng lúc chưa thu.
        b.HasIndex(x => x.SoGiay).IsUnique().HasFilter("thoigian_thu IS NULL").HasDatabaseName("ux_capphatgiay_ve_chua_thu");
    }
}

public class LuotRaVaoConfiguration : IEntityTypeConfiguration<LuotRaVao>
{
    public void Configure(EntityTypeBuilder<LuotRaVao> b)
    {
        b.ToTable("LUOTRAVAO", t =>
        {
            t.HasCheckConstraint("ck_luotravao_huongdi", "huongdi IN (1, 2, 3)");
            // Lượt thuộc một lần cấp vé hoặc một công văn thi ngoại ngữ.
            t.HasCheckConstraint("ck_luotravao_giayto", "(ma_lancap IS NOT NULL AND so_congvan IS NULL) OR (ma_lancap IS NULL AND so_congvan IS NOT NULL)");
            t.HasCheckConstraint("ck_luotravao_so_phutmuon", "so_phutmuon IS NULL OR so_phutmuon >= 0");
        });
        b.HasKey(x => x.MaLuot);
        b.Property(x => x.MaLuot).HasColumnName("ma_luot").UseIdentityColumn();
        b.Property(x => x.MaLanCap).HasColumnName("ma_lancap");
        b.Property(x => x.SoCongVan).HasColumnName("so_congvan").HasColumnType("varchar(20)").HasMaxLength(20);
        b.Property(x => x.MaHv).HasColumnName("ma_hv").HasColumnType("varchar(12)").HasMaxLength(12).IsRequired();
        b.Property(x => x.Huong).HasColumnName("huongdi").HasColumnType("tinyint");
        b.Property(x => x.TgGhi).HasColumnName("thoigian_ghi").HasColumnType("datetime");
        b.Property(x => x.NguoiGhi).HasColumnName("nguoi_ghi").HasColumnType("nvarchar(50)").HasMaxLength(50).IsRequired();
        b.Property(x => x.SoPhutMuon).HasColumnName("so_phutmuon");

        b.HasOne(x => x.CapPhat).WithMany().HasForeignKey(x => x.MaLanCap).HasConstraintName("fk_luotravao_capphatgiay").OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.CtThiNgoaiNgu).WithMany().HasForeignKey(x => new { x.SoCongVan, x.MaHv }).HasPrincipalKey(x => new { x.SoCongVan, x.MaHv })
            .IsRequired(false).HasConstraintName("fk_luotravao_ct_thingoaingu").OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.HocVien).WithMany().HasForeignKey(x => x.MaHv).HasConstraintName("fk_luotravao_hocvien").OnDelete(DeleteBehavior.Restrict);

        // Mỗi lần cấp có tối đa một lượt ra, một lượt vào, một lượt có mặt.
        b.HasIndex(x => new { x.MaLanCap, x.Huong }).IsUnique().HasFilter("ma_lancap IS NOT NULL").HasDatabaseName("ux_luotravao_lancap_huongdi");
        b.HasIndex(x => new { x.SoCongVan, x.MaHv, x.Huong }).IsUnique().HasFilter("so_congvan IS NOT NULL").HasDatabaseName("ux_luotravao_congvan_huongdi");
        b.HasIndex(x => x.TgGhi).HasDatabaseName("ix_luotravao_thoigian_ghi");
    }
}

public class ViPhamConfiguration : IEntityTypeConfiguration<ViPham>
{
    public void Configure(EntityTypeBuilder<ViPham> b)
    {
        b.ToTable("VIPHAM", t => t.HasCheckConstraint("ck_vipham_mucdo", "mucdo BETWEEN 1 AND 3"));
        b.HasKey(x => x.MaVp);
        b.Property(x => x.MaVp).HasColumnName("ma_vipham").UseIdentityColumn();
        b.Property(x => x.MaHv).HasColumnName("ma_hv").HasColumnType("varchar(12)").HasMaxLength(12).IsRequired();
        b.Property(x => x.MaLuot).HasColumnName("ma_luotravao");
        b.Property(x => x.TenViPham).HasColumnName("ten_vipham").HasColumnType("nvarchar(200)").HasMaxLength(200).IsRequired();
        b.Property(x => x.MucDo).HasColumnName("mucdo").HasColumnType("tinyint");
        b.Property(x => x.Tg).HasColumnName("ngay_ghinhan").HasColumnType("datetime");
        b.Property(x => x.MaNd).HasColumnName("ma_nd");
        b.Property(x => x.TenNd).HasColumnName("ten_nd").HasColumnType("nvarchar(50)").HasMaxLength(50).IsRequired();

        b.HasOne(x => x.HocVien).WithMany().HasForeignKey(x => x.MaHv).HasConstraintName("fk_vipham_hocvien").OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.LuotRaVao).WithMany().HasForeignKey(x => x.MaLuot).HasConstraintName("fk_vipham_luotravao").OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.MaNd).HasConstraintName("fk_vipham_nguoidung").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.MaHv, x.Tg }).HasDatabaseName("ix_vipham_hocvien_ngay_ghinhan");
        b.HasIndex(x => x.Tg).HasDatabaseName("ix_vipham_ngay_ghinhan");
    }
}
