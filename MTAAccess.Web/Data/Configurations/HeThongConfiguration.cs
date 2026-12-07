using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MTAAccess.Web.Data.Configurations;

// Nhóm bảng hệ thống: NGUOIDUNG (người dùng Identity), NHOMND, QUYEN, PHANQUYEN, LSDANGNHAP, NHATKYHD.

public class NguoiDungConfiguration : IEntityTypeConfiguration<NguoiDung>
{
    public void Configure(EntityTypeBuilder<NguoiDung> b)
    {
        b.ToTable("NGUOIDUNG", t => t.HasCheckConstraint("ck_nguoidung_tinhtrang", "tinhtrang IN (0, 1)"));
        b.HasKey(x => x.Id);
        // Cột theo ERD.
        b.Property(x => x.Id).HasColumnName("ma_nd").UseIdentityColumn();
        b.Property(x => x.UserName).HasColumnName("tendangnhap").HasColumnType("varchar(30)").HasMaxLength(30).IsRequired();
        b.Property(x => x.PasswordHash).HasColumnName("matkhau").HasColumnType("varchar(200)").HasMaxLength(200);
        b.Property(x => x.TenNd).HasColumnName("ten_nd").HasColumnType("nvarchar(50)").HasMaxLength(50).IsRequired();
        b.Property(x => x.CapBac).HasColumnName("capbac").HasColumnType("nvarchar(30)").HasMaxLength(30);
        b.Property(x => x.ChucVu).HasColumnName("chucvu").HasColumnType("nvarchar(40)").HasMaxLength(40);
        b.Property(x => x.MaDv).HasColumnName("donvi").HasColumnType("varchar(10)").HasMaxLength(10).IsRequired();
        b.Property(x => x.TinhTrang).HasColumnName("tinhtrang").HasColumnType("tinyint");
        // Cột bổ sung: khóa ngoại tới NHOMND (đường nối NHOMND – NGUOIDUNG trên ERD).
        b.Property(x => x.NhomQuyen).HasColumnName("ma_nhom").HasColumnType("tinyint");
        // Cột kỹ thuật bắt buộc của ASP.NET Core Identity.
        b.Property(x => x.NormalizedUserName).HasColumnName("tendangnhap_chuanhoa").HasColumnType("varchar(30)").HasMaxLength(30);
        b.Property(x => x.SecurityStamp).HasColumnName("tem_baomat").HasColumnType("varchar(64)").HasMaxLength(64);
        b.Property(x => x.ConcurrencyStamp).HasColumnName("tem_dongbo").HasColumnType("varchar(64)").HasMaxLength(64).IsConcurrencyToken();
        b.Property(x => x.AccessFailedCount).HasColumnName("so_lan_sai");
        b.Property(x => x.LockoutEnd).HasColumnName("khoa_den");
        b.Property(x => x.LockoutEnabled).HasColumnName("cho_phep_khoa");

        // Không dùng thư điện tử, điện thoại, xác thực hai lớp.
        b.Ignore(x => x.Email);
        b.Ignore(x => x.NormalizedEmail);
        b.Ignore(x => x.EmailConfirmed);
        b.Ignore(x => x.PhoneNumber);
        b.Ignore(x => x.PhoneNumberConfirmed);
        b.Ignore(x => x.TwoFactorEnabled);

        b.HasIndex(x => x.UserName).IsUnique().HasDatabaseName("ux_nguoidung_tendangnhap");
        b.HasIndex(x => x.NormalizedUserName).IsUnique().HasDatabaseName("ux_nguoidung_tendangnhap_chuanhoa");
        b.HasIndex(x => x.MaDv).HasDatabaseName("ix_nguoidung_donvi");
        b.HasOne(x => x.Nhom).WithMany().HasForeignKey(x => x.NhomQuyen).HasConstraintName("fk_nguoidung_nhomnd").OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.DonVi).WithMany().HasForeignKey(x => x.MaDv).HasConstraintName("fk_nguoidung_donvi").OnDelete(DeleteBehavior.Restrict);
    }
}

/// <summary>Các bảng phụ bắt buộc của Identity (không dùng trong nghiệp vụ, giữ để Identity hoạt động đầy đủ).</summary>
public class NguoiDungPhuConfiguration :
    IEntityTypeConfiguration<IdentityUserClaim<int>>,
    IEntityTypeConfiguration<IdentityUserLogin<int>>,
    IEntityTypeConfiguration<IdentityUserToken<int>>
{
    public void Configure(EntityTypeBuilder<IdentityUserClaim<int>> b) => b.ToTable("NGUOIDUNG_CLAIM");
    public void Configure(EntityTypeBuilder<IdentityUserLogin<int>> b) => b.ToTable("NGUOIDUNG_DANGNHAP_NGOAI");
    public void Configure(EntityTypeBuilder<IdentityUserToken<int>> b) => b.ToTable("NGUOIDUNG_TOKEN");
}

public class NhomQuyenConfiguration : IEntityTypeConfiguration<NhomQuyen>
{
    public void Configure(EntityTypeBuilder<NhomQuyen> b)
    {
        b.ToTable("NHOMND");
        b.HasKey(x => x.MaNhom);
        b.Property(x => x.MaNhom).HasColumnName("ma_nhom").HasColumnType("tinyint").ValueGeneratedNever();
        b.Property(x => x.TenNhom).HasColumnName("ten_nhom").HasColumnType("nvarchar(50)").HasMaxLength(50).IsRequired();
        b.Property(x => x.MoTa).HasColumnName("mota").HasColumnType("nvarchar(200)").HasMaxLength(200);
    }
}

public class QuyenConfiguration : IEntityTypeConfiguration<Quyen>
{
    public void Configure(EntityTypeBuilder<Quyen> b)
    {
        b.ToTable("QUYEN");
        b.HasKey(x => x.MaQuyen);
        b.Property(x => x.MaQuyen).HasColumnName("ma_quyen").HasColumnType("varchar(10)").HasMaxLength(10);
        b.Property(x => x.TenQuyen).HasColumnName("ten_quyen").HasColumnType("nvarchar(80)").HasMaxLength(80).IsRequired();
        b.Property(x => x.MoTa).HasColumnName("mota").HasColumnType("nvarchar(200)").HasMaxLength(200);
    }
}

public class PhanQuyenConfiguration : IEntityTypeConfiguration<PhanQuyen>
{
    public void Configure(EntityTypeBuilder<PhanQuyen> b)
    {
        b.ToTable("PHANQUYEN");
        b.HasKey(x => new { x.MaQuyen, x.MaNhom });
        b.Property(x => x.MaQuyen).HasColumnName("ma_quyen").HasColumnType("varchar(10)").HasMaxLength(10);
        b.Property(x => x.MaNhom).HasColumnName("ma_nhom").HasColumnType("tinyint");
        b.HasOne(x => x.NhomQuyen).WithMany(x => x.PhanQuyens).HasForeignKey(x => x.MaNhom)
            .HasConstraintName("fk_phanquyen_nhomnd").OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Quyen).WithMany().HasForeignKey(x => x.MaQuyen)
            .HasConstraintName("fk_phanquyen_quyen").OnDelete(DeleteBehavior.Cascade);
        b.HasIndex(x => x.MaNhom).HasDatabaseName("ix_phanquyen_ma_nhom");
    }
}

public class LichSuDangNhapConfiguration : IEntityTypeConfiguration<LichSuDangNhap>
{
    public void Configure(EntityTypeBuilder<LichSuDangNhap> b)
    {
        b.ToTable("LSDANGNHAP");
        b.HasKey(x => x.MaLsdn);
        b.Property(x => x.MaLsdn).HasColumnName("ma_lsdn").HasColumnType("bigint").UseIdentityColumn();
        b.Property(x => x.TgDangNhap).HasColumnName("thoigiandangnhap").HasColumnType("datetime");
        b.Property(x => x.TgDangXuat).HasColumnName("thoigiandangxuat").HasColumnType("datetime");
        b.Property(x => x.MaNd).HasColumnName("ma_nd");
        b.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.MaNd).HasConstraintName("fk_lsdangnhap_nguoidung").OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.MaNd, x.TgDangNhap }).HasDatabaseName("ix_lsdangnhap_ma_nd_thoigian");
    }
}

public class NhatKyConfiguration : IEntityTypeConfiguration<NhatKy>
{
    public void Configure(EntityTypeBuilder<NhatKy> b)
    {
        b.ToTable("NHATKYHD");
        b.HasKey(x => x.MaNk);
        b.Property(x => x.MaNk).HasColumnName("ma_nk").HasColumnType("bigint").UseIdentityColumn();
        b.Property(x => x.MaNd).HasColumnName("ma_nd");
        b.Property(x => x.Tg).HasColumnName("thoigian").HasColumnType("datetime");
        b.Property(x => x.HanhDong).HasColumnName("hanhdong").HasColumnType("nvarchar(40)").HasMaxLength(40).IsRequired();
        b.Property(x => x.BangTacDong).HasColumnName("ten_bang").HasColumnType("varchar(30)").HasMaxLength(30).IsRequired();
        b.Property(x => x.KhoaBanGhi).HasColumnName("ma_banghi").HasColumnType("varchar(60)").HasMaxLength(60);
        b.Property(x => x.GiaTriCu).HasColumnName("giatri_cu").HasColumnType("nvarchar(max)");
        b.Property(x => x.GiaTriMoi).HasColumnName("giatri_moi").HasColumnType("nvarchar(max)");
        b.Property(x => x.MaBamNoiTiep).HasColumnName("ma_kiemtra").HasColumnType("varbinary(32)").HasMaxLength(32).IsRequired();

        b.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.MaNd).HasConstraintName("fk_nhatkyhd_nguoidung").OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => x.Tg).HasDatabaseName("ix_nhatkyhd_thoigian");
        b.HasIndex(x => new { x.MaNd, x.Tg }).HasDatabaseName("ix_nhatkyhd_ma_nd_thoigian");
    }
}
