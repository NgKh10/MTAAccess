using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MTAAccess.Web.Data.Configurations;

// Nhóm bảng tổ chức và danh mục: DONVI, CAPBAC, CHUCVU, HOCVIEN.
// Tên bảng, tên trường theo ERD trong báo cáo của nhóm (Docs/CSDL.md).

public class DonViConfiguration : IEntityTypeConfiguration<DonVi>
{
    public void Configure(EntityTypeBuilder<DonVi> b)
    {
        b.ToTable("DONVI", t => t.HasCheckConstraint("ck_donvi_cap_donvi", "cap_donvi BETWEEN 1 AND 5"));
        b.HasKey(x => x.MaDv);
        b.Property(x => x.MaDv).HasColumnName("ma_donvi").HasColumnType("varchar(10)").HasMaxLength(10);
        b.Property(x => x.TenDv).HasColumnName("ten_donvi").HasColumnType("nvarchar(60)").HasMaxLength(60).IsRequired();
        b.Property(x => x.CapDv).HasColumnName("cap_donvi").HasColumnType("tinyint");
        b.Property(x => x.MaDvCha).HasColumnName("donvi_captren").HasColumnType("varchar(10)").HasMaxLength(10);
        b.HasOne(x => x.DonViCha).WithMany(x => x.DonViCon).HasForeignKey(x => x.MaDvCha)
            .HasConstraintName("fk_donvi_donvi").OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => x.MaDvCha).HasDatabaseName("ix_donvi_donvi_captren");
    }
}

public class CapBacConfiguration : IEntityTypeConfiguration<CapBac>
{
    public void Configure(EntityTypeBuilder<CapBac> b)
    {
        b.ToTable("CAPBAC");
        b.HasKey(x => x.MaCapBac);
        b.Property(x => x.MaCapBac).HasColumnName("ma_capbac").HasColumnType("tinyint").ValueGeneratedNever();
        b.Property(x => x.TenCapBac).HasColumnName("ten_capbac").HasColumnType("nvarchar(30)").HasMaxLength(30).IsRequired();
    }
}

public class ChucVuConfiguration : IEntityTypeConfiguration<ChucVu>
{
    public void Configure(EntityTypeBuilder<ChucVu> b)
    {
        b.ToTable("CHUCVU");
        b.HasKey(x => x.MaChucVu);
        b.Property(x => x.MaChucVu).HasColumnName("ma_chucvu").HasColumnType("tinyint").ValueGeneratedNever();
        b.Property(x => x.TenChucVu).HasColumnName("ten_chucvu").HasColumnType("nvarchar(40)").HasMaxLength(40).IsRequired();
    }
}

public class HocVienConfiguration : IEntityTypeConfiguration<HocVien>
{
    public void Configure(EntityTypeBuilder<HocVien> b)
    {
        b.ToTable("HOCVIEN");
        b.HasKey(x => x.MaHv);
        b.Property(x => x.MaHv).HasColumnName("ma_hv").HasColumnType("varchar(12)").HasMaxLength(12);
        b.Property(x => x.MaCapBac).HasColumnName("ma_capbac").HasColumnType("tinyint");
        b.Property(x => x.MaChucVu).HasColumnName("ma_chucvu").HasColumnType("tinyint");
        b.Property(x => x.MaLop).HasColumnName("ma_donvi").HasColumnType("varchar(10)").HasMaxLength(10).IsRequired();
        b.Property(x => x.HoTen).HasColumnName("ten_hv").HasColumnType("nvarchar(50)").HasMaxLength(50).IsRequired();

        b.HasOne(x => x.CapBac).WithMany().HasForeignKey(x => x.MaCapBac).HasConstraintName("fk_hocvien_capbac").OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ChucVu).WithMany().HasForeignKey(x => x.MaChucVu).HasConstraintName("fk_hocvien_chucvu").OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Lop).WithMany(x => x.HocViens).HasForeignKey(x => x.MaLop).HasConstraintName("fk_hocvien_donvi").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => x.MaLop).HasDatabaseName("ix_hocvien_ma_donvi");
        b.HasIndex(x => x.HoTen).HasDatabaseName("ix_hocvien_ten_hv");
    }
}
