using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MTAAccess.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class KhoiTao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CAPBAC",
                columns: table => new
                {
                    ma_capbac = table.Column<byte>(type: "tinyint", nullable: false),
                    ten_capbac = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CAPBAC", x => x.ma_capbac);
                });

            migrationBuilder.CreateTable(
                name: "CHUCVU",
                columns: table => new
                {
                    ma_chucvu = table.Column<byte>(type: "tinyint", nullable: false),
                    ten_chucvu = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CHUCVU", x => x.ma_chucvu);
                });

            migrationBuilder.CreateTable(
                name: "DONVI",
                columns: table => new
                {
                    ma_donvi = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    ten_donvi = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    cap_donvi = table.Column<byte>(type: "tinyint", nullable: false),
                    donvi_captren = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DONVI", x => x.ma_donvi);
                    table.CheckConstraint("ck_donvi_cap_donvi", "cap_donvi BETWEEN 1 AND 5");
                    table.ForeignKey(
                        name: "fk_donvi_donvi",
                        column: x => x.donvi_captren,
                        principalTable: "DONVI",
                        principalColumn: "ma_donvi",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NHOMND",
                columns: table => new
                {
                    ma_nhom = table.Column<byte>(type: "tinyint", nullable: false),
                    ten_nhom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    mota = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NHOMND", x => x.ma_nhom);
                });

            migrationBuilder.CreateTable(
                name: "QUYEN",
                columns: table => new
                {
                    ma_quyen = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    ten_quyen = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    mota = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QUYEN", x => x.ma_quyen);
                });

            migrationBuilder.CreateTable(
                name: "GIAYRAVAO",
                columns: table => new
                {
                    so_giay = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: false),
                    loaigiay = table.Column<byte>(type: "tinyint", nullable: false),
                    donvi = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    trangthai_giay = table.Column<byte>(type: "tinyint", nullable: false),
                    trangthai_tichke = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GIAYRAVAO", x => x.so_giay);
                    table.CheckConstraint("ck_giayravao_loaigiay", "loaigiay = 1");
                    table.CheckConstraint("ck_giayravao_trangthai_giay", "trangthai_giay BETWEEN 0 AND 3");
                    table.CheckConstraint("ck_giayravao_trangthai_tichke", "trangthai_tichke BETWEEN 0 AND 2");
                    table.ForeignKey(
                        name: "fk_giayravao_donvi",
                        column: x => x.donvi,
                        principalTable: "DONVI",
                        principalColumn: "ma_donvi",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HOCVIEN",
                columns: table => new
                {
                    ma_hv = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: false),
                    ten_hv = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ma_capbac = table.Column<byte>(type: "tinyint", nullable: false),
                    ma_chucvu = table.Column<byte>(type: "tinyint", nullable: false),
                    ma_donvi = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HOCVIEN", x => x.ma_hv);
                    table.ForeignKey(
                        name: "fk_hocvien_capbac",
                        column: x => x.ma_capbac,
                        principalTable: "CAPBAC",
                        principalColumn: "ma_capbac",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_hocvien_chucvu",
                        column: x => x.ma_chucvu,
                        principalTable: "CHUCVU",
                        principalColumn: "ma_chucvu",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_hocvien_donvi",
                        column: x => x.ma_donvi,
                        principalTable: "DONVI",
                        principalColumn: "ma_donvi",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NGUOIDUNG",
                columns: table => new
                {
                    ma_nd = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ten_nd = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    capbac = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    chucvu = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    donvi = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    tinhtrang = table.Column<byte>(type: "tinyint", nullable: false),
                    ma_nhom = table.Column<byte>(type: "tinyint", nullable: false),
                    tendangnhap = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    tendangnhap_chuanhoa = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true),
                    matkhau = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    tem_baomat = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true),
                    tem_dongbo = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true),
                    khoa_den = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    cho_phep_khoa = table.Column<bool>(type: "bit", nullable: false),
                    so_lan_sai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NGUOIDUNG", x => x.ma_nd);
                    table.CheckConstraint("ck_nguoidung_tinhtrang", "tinhtrang IN (0, 1)");
                    table.ForeignKey(
                        name: "fk_nguoidung_donvi",
                        column: x => x.donvi,
                        principalTable: "DONVI",
                        principalColumn: "ma_donvi",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_nguoidung_nhomnd",
                        column: x => x.ma_nhom,
                        principalTable: "NHOMND",
                        principalColumn: "ma_nhom",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PHANQUYEN",
                columns: table => new
                {
                    ma_quyen = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    ma_nhom = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PHANQUYEN", x => new { x.ma_quyen, x.ma_nhom });
                    table.ForeignKey(
                        name: "fk_phanquyen_nhomnd",
                        column: x => x.ma_nhom,
                        principalTable: "NHOMND",
                        principalColumn: "ma_nhom",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_phanquyen_quyen",
                        column: x => x.ma_quyen,
                        principalTable: "QUYEN",
                        principalColumn: "ma_quyen",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LSDANGNHAP",
                columns: table => new
                {
                    ma_lsdn = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    thoigiandangnhap = table.Column<DateTime>(type: "datetime", nullable: false),
                    thoigiandangxuat = table.Column<DateTime>(type: "datetime", nullable: true),
                    ma_nd = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LSDANGNHAP", x => x.ma_lsdn);
                    table.ForeignKey(
                        name: "fk_lsdangnhap_nguoidung",
                        column: x => x.ma_nd,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "ma_nd",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NGUOIDUNG_CLAIM",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NGUOIDUNG_CLAIM", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NGUOIDUNG_CLAIM_NGUOIDUNG_UserId",
                        column: x => x.UserId,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "ma_nd",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NGUOIDUNG_DANGNHAP_NGOAI",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NGUOIDUNG_DANGNHAP_NGOAI", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_NGUOIDUNG_DANGNHAP_NGOAI_NGUOIDUNG_UserId",
                        column: x => x.UserId,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "ma_nd",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NGUOIDUNG_TOKEN",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NGUOIDUNG_TOKEN", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_NGUOIDUNG_TOKEN_NGUOIDUNG_UserId",
                        column: x => x.UserId,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "ma_nd",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NHATKYHD",
                columns: table => new
                {
                    ma_nk = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ma_nd = table.Column<int>(type: "int", nullable: true),
                    thoigian = table.Column<DateTime>(type: "datetime", nullable: false),
                    hanhdong = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ten_bang = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    ma_banghi = table.Column<string>(type: "varchar(60)", maxLength: 60, nullable: true),
                    giatri_cu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    giatri_moi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ma_kiemtra = table.Column<byte[]>(type: "varbinary(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NHATKYHD", x => x.ma_nk);
                    table.ForeignKey(
                        name: "fk_nhatkyhd_nguoidung",
                        column: x => x.ma_nd,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "ma_nd",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RANGOAI",
                columns: table => new
                {
                    ma_rangoai = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ma_hv = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: false),
                    loai_rangoai = table.Column<byte>(type: "tinyint", nullable: false),
                    ngay_dk = table.Column<DateTime>(type: "datetime", nullable: false),
                    thoigian_ra = table.Column<DateTime>(type: "datetime", nullable: false),
                    thoigian_vao = table.Column<DateTime>(type: "datetime", nullable: false),
                    diadiem_rn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    lydo_rn = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ch_c = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ch_tieudoan = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    trangthai_duyet = table.Column<byte>(type: "tinyint", nullable: false),
                    ma_nd = table.Column<int>(type: "int", nullable: false),
                    ten_nd = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RANGOAI", x => x.ma_rangoai);
                    table.CheckConstraint("ck_rangoai_loai_rangoai", "loai_rangoai IN (1, 2)");
                    table.CheckConstraint("ck_rangoai_thoigian", "thoigian_vao > thoigian_ra");
                    table.CheckConstraint("ck_rangoai_trangthai_duyet", "trangthai_duyet BETWEEN 0 AND 5");
                    table.ForeignKey(
                        name: "fk_rangoai_hocvien",
                        column: x => x.ma_hv,
                        principalTable: "HOCVIEN",
                        principalColumn: "ma_hv",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_rangoai_nguoidung",
                        column: x => x.ma_nd,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "ma_nd",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "THINGOAINGU",
                columns: table => new
                {
                    so_congvan = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    ngay_qd = table.Column<DateOnly>(type: "date", nullable: false),
                    donvi_denghi = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    chihuy_d = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    thutruong_hocvien = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    trangthai_duyet = table.Column<byte>(type: "tinyint", nullable: false),
                    ma_nd = table.Column<int>(type: "int", nullable: false),
                    ten_nd = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_THINGOAINGU", x => x.so_congvan);
                    table.CheckConstraint("ck_thingoaingu_trangthai_duyet", "trangthai_duyet BETWEEN 0 AND 5");
                    table.ForeignKey(
                        name: "fk_thingoaingu_donvi",
                        column: x => x.donvi_denghi,
                        principalTable: "DONVI",
                        principalColumn: "ma_donvi",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_thingoaingu_nguoidung",
                        column: x => x.ma_nd,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "ma_nd",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TRANHTHU",
                columns: table => new
                {
                    so_giaynp = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false),
                    ma_hv = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: false),
                    ngaylap = table.Column<DateTime>(type: "datetime", nullable: false),
                    thoigian_nghi = table.Column<DateTime>(type: "datetime", nullable: false),
                    thoigian_traphep = table.Column<DateTime>(type: "datetime", nullable: false),
                    diadiem_tt = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    lydo_tt = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ch_pheduyet = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ch_d = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    thutruong_hv = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    trangthai_duyet = table.Column<byte>(type: "tinyint", nullable: false),
                    ma_nd = table.Column<int>(type: "int", nullable: false),
                    ten_nd = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TRANHTHU", x => x.so_giaynp);
                    table.CheckConstraint("ck_tranhthu_thoigian", "thoigian_traphep > thoigian_nghi");
                    table.CheckConstraint("ck_tranhthu_trangthai_duyet", "trangthai_duyet BETWEEN 0 AND 5");
                    table.ForeignKey(
                        name: "fk_tranhthu_hocvien",
                        column: x => x.ma_hv,
                        principalTable: "HOCVIEN",
                        principalColumn: "ma_hv",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_tranhthu_nguoidung",
                        column: x => x.ma_nd,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "ma_nd",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CT_THINGOAINGU",
                columns: table => new
                {
                    so_congvan = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    ma_hv = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: false),
                    thoigian_di = table.Column<DateTime>(type: "datetime", nullable: false),
                    thoigian_ve = table.Column<DateTime>(type: "datetime", nullable: false),
                    diadiem = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CT_THINGOAINGU", x => new { x.so_congvan, x.ma_hv });
                    table.CheckConstraint("ck_ct_thingoaingu_thoigian", "thoigian_ve > thoigian_di");
                    table.ForeignKey(
                        name: "fk_ct_thingoaingu_hocvien",
                        column: x => x.ma_hv,
                        principalTable: "HOCVIEN",
                        principalColumn: "ma_hv",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_ct_thingoaingu_thingoaingu",
                        column: x => x.so_congvan,
                        principalTable: "THINGOAINGU",
                        principalColumn: "so_congvan",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CAPPHATGIAY",
                columns: table => new
                {
                    ma_lancap = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    so_giay = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: false),
                    so_giaynp = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true),
                    ma_rangoai = table.Column<int>(type: "int", nullable: true),
                    nguoicap = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    thoigian_cap = table.Column<DateTime>(type: "datetime", nullable: false),
                    thoigian_thu = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CAPPHATGIAY", x => x.ma_lancap);
                    table.CheckConstraint("ck_capphatgiay_mot_don", "(ma_rangoai IS NULL AND so_giaynp IS NOT NULL) OR (ma_rangoai IS NOT NULL AND so_giaynp IS NULL)");
                    table.CheckConstraint("ck_capphatgiay_thoigian_thu", "thoigian_thu IS NULL OR thoigian_thu >= thoigian_cap");
                    table.ForeignKey(
                        name: "fk_capphatgiay_giayravao",
                        column: x => x.so_giay,
                        principalTable: "GIAYRAVAO",
                        principalColumn: "so_giay",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_capphatgiay_rangoai",
                        column: x => x.ma_rangoai,
                        principalTable: "RANGOAI",
                        principalColumn: "ma_rangoai",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_capphatgiay_tranhthu",
                        column: x => x.so_giaynp,
                        principalTable: "TRANHTHU",
                        principalColumn: "so_giaynp",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LUOTRAVAO",
                columns: table => new
                {
                    ma_luot = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ma_lancap = table.Column<int>(type: "int", nullable: true),
                    so_congvan = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
                    ma_hv = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: false),
                    huongdi = table.Column<byte>(type: "tinyint", nullable: false),
                    thoigian_ghi = table.Column<DateTime>(type: "datetime", nullable: false),
                    nguoi_ghi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    so_phutmuon = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LUOTRAVAO", x => x.ma_luot);
                    table.CheckConstraint("ck_luotravao_giayto", "(ma_lancap IS NOT NULL AND so_congvan IS NULL) OR (ma_lancap IS NULL AND so_congvan IS NOT NULL)");
                    table.CheckConstraint("ck_luotravao_huongdi", "huongdi IN (1, 2, 3)");
                    table.CheckConstraint("ck_luotravao_so_phutmuon", "so_phutmuon IS NULL OR so_phutmuon >= 0");
                    table.ForeignKey(
                        name: "fk_luotravao_capphatgiay",
                        column: x => x.ma_lancap,
                        principalTable: "CAPPHATGIAY",
                        principalColumn: "ma_lancap",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_luotravao_ct_thingoaingu",
                        columns: x => new { x.so_congvan, x.ma_hv },
                        principalTable: "CT_THINGOAINGU",
                        principalColumns: new[] { "so_congvan", "ma_hv" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_luotravao_hocvien",
                        column: x => x.ma_hv,
                        principalTable: "HOCVIEN",
                        principalColumn: "ma_hv",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VIPHAM",
                columns: table => new
                {
                    ma_vipham = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ma_hv = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: false),
                    ma_luotravao = table.Column<int>(type: "int", nullable: true),
                    ten_vipham = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    mucdo = table.Column<byte>(type: "tinyint", nullable: false),
                    ngay_ghinhan = table.Column<DateTime>(type: "datetime", nullable: false),
                    ma_nd = table.Column<int>(type: "int", nullable: false),
                    ten_nd = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VIPHAM", x => x.ma_vipham);
                    table.CheckConstraint("ck_vipham_mucdo", "mucdo BETWEEN 1 AND 3");
                    table.ForeignKey(
                        name: "fk_vipham_hocvien",
                        column: x => x.ma_hv,
                        principalTable: "HOCVIEN",
                        principalColumn: "ma_hv",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_vipham_luotravao",
                        column: x => x.ma_luotravao,
                        principalTable: "LUOTRAVAO",
                        principalColumn: "ma_luot",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_vipham_nguoidung",
                        column: x => x.ma_nd,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "ma_nd",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_capphatgiay_ma_rangoai",
                table: "CAPPHATGIAY",
                column: "ma_rangoai");

            migrationBuilder.CreateIndex(
                name: "ix_capphatgiay_so_giaynp",
                table: "CAPPHATGIAY",
                column: "so_giaynp");

            migrationBuilder.CreateIndex(
                name: "ux_capphatgiay_ve_chua_thu",
                table: "CAPPHATGIAY",
                column: "so_giay",
                unique: true,
                filter: "thoigian_thu IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_ct_thingoaingu_ma_hv",
                table: "CT_THINGOAINGU",
                column: "ma_hv");

            migrationBuilder.CreateIndex(
                name: "ix_donvi_donvi_captren",
                table: "DONVI",
                column: "donvi_captren");

            migrationBuilder.CreateIndex(
                name: "ix_giayravao_donvi_trangthai",
                table: "GIAYRAVAO",
                columns: new[] { "donvi", "trangthai_giay" });

            migrationBuilder.CreateIndex(
                name: "IX_HOCVIEN_ma_capbac",
                table: "HOCVIEN",
                column: "ma_capbac");

            migrationBuilder.CreateIndex(
                name: "IX_HOCVIEN_ma_chucvu",
                table: "HOCVIEN",
                column: "ma_chucvu");

            migrationBuilder.CreateIndex(
                name: "ix_hocvien_ma_donvi",
                table: "HOCVIEN",
                column: "ma_donvi");

            migrationBuilder.CreateIndex(
                name: "ix_hocvien_ten_hv",
                table: "HOCVIEN",
                column: "ten_hv");

            migrationBuilder.CreateIndex(
                name: "ix_lsdangnhap_ma_nd_thoigian",
                table: "LSDANGNHAP",
                columns: new[] { "ma_nd", "thoigiandangnhap" });

            migrationBuilder.CreateIndex(
                name: "IX_LUOTRAVAO_ma_hv",
                table: "LUOTRAVAO",
                column: "ma_hv");

            migrationBuilder.CreateIndex(
                name: "ix_luotravao_thoigian_ghi",
                table: "LUOTRAVAO",
                column: "thoigian_ghi");

            migrationBuilder.CreateIndex(
                name: "ux_luotravao_congvan_huongdi",
                table: "LUOTRAVAO",
                columns: new[] { "so_congvan", "ma_hv", "huongdi" },
                unique: true,
                filter: "so_congvan IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ux_luotravao_lancap_huongdi",
                table: "LUOTRAVAO",
                columns: new[] { "ma_lancap", "huongdi" },
                unique: true,
                filter: "ma_lancap IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_nguoidung_donvi",
                table: "NGUOIDUNG",
                column: "donvi");

            migrationBuilder.CreateIndex(
                name: "IX_NGUOIDUNG_ma_nhom",
                table: "NGUOIDUNG",
                column: "ma_nhom");

            migrationBuilder.CreateIndex(
                name: "ux_nguoidung_tendangnhap",
                table: "NGUOIDUNG",
                column: "tendangnhap",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_nguoidung_tendangnhap_chuanhoa",
                table: "NGUOIDUNG",
                column: "tendangnhap_chuanhoa",
                unique: true,
                filter: "[tendangnhap_chuanhoa] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_NGUOIDUNG_CLAIM_UserId",
                table: "NGUOIDUNG_CLAIM",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_NGUOIDUNG_DANGNHAP_NGOAI_UserId",
                table: "NGUOIDUNG_DANGNHAP_NGOAI",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "ix_nhatkyhd_ma_nd_thoigian",
                table: "NHATKYHD",
                columns: new[] { "ma_nd", "thoigian" });

            migrationBuilder.CreateIndex(
                name: "ix_nhatkyhd_thoigian",
                table: "NHATKYHD",
                column: "thoigian");

            migrationBuilder.CreateIndex(
                name: "ix_phanquyen_ma_nhom",
                table: "PHANQUYEN",
                column: "ma_nhom");

            migrationBuilder.CreateIndex(
                name: "ix_rangoai_hocvien_thoigian_ra",
                table: "RANGOAI",
                columns: new[] { "ma_hv", "thoigian_ra" });

            migrationBuilder.CreateIndex(
                name: "IX_RANGOAI_ma_nd",
                table: "RANGOAI",
                column: "ma_nd");

            migrationBuilder.CreateIndex(
                name: "ix_rangoai_trangthai_duyet",
                table: "RANGOAI",
                column: "trangthai_duyet");

            migrationBuilder.CreateIndex(
                name: "IX_THINGOAINGU_donvi_denghi",
                table: "THINGOAINGU",
                column: "donvi_denghi");

            migrationBuilder.CreateIndex(
                name: "IX_THINGOAINGU_ma_nd",
                table: "THINGOAINGU",
                column: "ma_nd");

            migrationBuilder.CreateIndex(
                name: "ix_tranhthu_hocvien_thoigian_nghi",
                table: "TRANHTHU",
                columns: new[] { "ma_hv", "thoigian_nghi" });

            migrationBuilder.CreateIndex(
                name: "IX_TRANHTHU_ma_nd",
                table: "TRANHTHU",
                column: "ma_nd");

            migrationBuilder.CreateIndex(
                name: "ix_vipham_hocvien_ngay_ghinhan",
                table: "VIPHAM",
                columns: new[] { "ma_hv", "ngay_ghinhan" });

            migrationBuilder.CreateIndex(
                name: "IX_VIPHAM_ma_luotravao",
                table: "VIPHAM",
                column: "ma_luotravao");

            migrationBuilder.CreateIndex(
                name: "IX_VIPHAM_ma_nd",
                table: "VIPHAM",
                column: "ma_nd");

            migrationBuilder.CreateIndex(
                name: "ix_vipham_ngay_ghinhan",
                table: "VIPHAM",
                column: "ngay_ghinhan");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LSDANGNHAP");

            migrationBuilder.DropTable(
                name: "NGUOIDUNG_CLAIM");

            migrationBuilder.DropTable(
                name: "NGUOIDUNG_DANGNHAP_NGOAI");

            migrationBuilder.DropTable(
                name: "NGUOIDUNG_TOKEN");

            migrationBuilder.DropTable(
                name: "NHATKYHD");

            migrationBuilder.DropTable(
                name: "PHANQUYEN");

            migrationBuilder.DropTable(
                name: "VIPHAM");

            migrationBuilder.DropTable(
                name: "QUYEN");

            migrationBuilder.DropTable(
                name: "LUOTRAVAO");

            migrationBuilder.DropTable(
                name: "CAPPHATGIAY");

            migrationBuilder.DropTable(
                name: "CT_THINGOAINGU");

            migrationBuilder.DropTable(
                name: "GIAYRAVAO");

            migrationBuilder.DropTable(
                name: "RANGOAI");

            migrationBuilder.DropTable(
                name: "TRANHTHU");

            migrationBuilder.DropTable(
                name: "THINGOAINGU");

            migrationBuilder.DropTable(
                name: "HOCVIEN");

            migrationBuilder.DropTable(
                name: "NGUOIDUNG");

            migrationBuilder.DropTable(
                name: "CAPBAC");

            migrationBuilder.DropTable(
                name: "CHUCVU");

            migrationBuilder.DropTable(
                name: "DONVI");

            migrationBuilder.DropTable(
                name: "NHOMND");
        }
    }
}
