IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [CAPBAC] (
    [ma_capbac] tinyint NOT NULL,
    [ten_capbac] nvarchar(30) NOT NULL,
    CONSTRAINT [PK_CAPBAC] PRIMARY KEY ([ma_capbac])
);
GO

CREATE TABLE [CHUCVU] (
    [ma_chucvu] tinyint NOT NULL,
    [ten_chucvu] nvarchar(40) NOT NULL,
    CONSTRAINT [PK_CHUCVU] PRIMARY KEY ([ma_chucvu])
);
GO

CREATE TABLE [DONVI] (
    [ma_donvi] varchar(10) NOT NULL,
    [ten_donvi] nvarchar(60) NOT NULL,
    [cap_donvi] tinyint NOT NULL,
    [donvi_captren] varchar(10) NULL,
    CONSTRAINT [PK_DONVI] PRIMARY KEY ([ma_donvi]),
    CONSTRAINT [ck_donvi_cap_donvi] CHECK (cap_donvi BETWEEN 1 AND 5),
    CONSTRAINT [fk_donvi_donvi] FOREIGN KEY ([donvi_captren]) REFERENCES [DONVI] ([ma_donvi]) ON DELETE NO ACTION
);
GO

CREATE TABLE [NHOMND] (
    [ma_nhom] tinyint NOT NULL,
    [ten_nhom] nvarchar(50) NOT NULL,
    [mota] nvarchar(200) NULL,
    CONSTRAINT [PK_NHOMND] PRIMARY KEY ([ma_nhom])
);
GO

CREATE TABLE [QUYEN] (
    [ma_quyen] varchar(10) NOT NULL,
    [ten_quyen] nvarchar(80) NOT NULL,
    [mota] nvarchar(200) NULL,
    CONSTRAINT [PK_QUYEN] PRIMARY KEY ([ma_quyen])
);
GO

CREATE TABLE [GIAYRAVAO] (
    [so_giay] varchar(12) NOT NULL,
    [loaigiay] tinyint NOT NULL,
    [donvi] varchar(10) NOT NULL,
    [trangthai_giay] tinyint NOT NULL,
    [trangthai_tichke] tinyint NOT NULL,
    CONSTRAINT [PK_GIAYRAVAO] PRIMARY KEY ([so_giay]),
    CONSTRAINT [ck_giayravao_loaigiay] CHECK (loaigiay = 1),
    CONSTRAINT [ck_giayravao_trangthai_giay] CHECK (trangthai_giay BETWEEN 0 AND 3),
    CONSTRAINT [ck_giayravao_trangthai_tichke] CHECK (trangthai_tichke BETWEEN 0 AND 2),
    CONSTRAINT [fk_giayravao_donvi] FOREIGN KEY ([donvi]) REFERENCES [DONVI] ([ma_donvi]) ON DELETE NO ACTION
);
GO

CREATE TABLE [HOCVIEN] (
    [ma_hv] varchar(12) NOT NULL,
    [ten_hv] nvarchar(50) NOT NULL,
    [ma_capbac] tinyint NOT NULL,
    [ma_chucvu] tinyint NOT NULL,
    [ma_donvi] varchar(10) NOT NULL,
    CONSTRAINT [PK_HOCVIEN] PRIMARY KEY ([ma_hv]),
    CONSTRAINT [fk_hocvien_capbac] FOREIGN KEY ([ma_capbac]) REFERENCES [CAPBAC] ([ma_capbac]) ON DELETE NO ACTION,
    CONSTRAINT [fk_hocvien_chucvu] FOREIGN KEY ([ma_chucvu]) REFERENCES [CHUCVU] ([ma_chucvu]) ON DELETE NO ACTION,
    CONSTRAINT [fk_hocvien_donvi] FOREIGN KEY ([ma_donvi]) REFERENCES [DONVI] ([ma_donvi]) ON DELETE NO ACTION
);
GO

CREATE TABLE [NGUOIDUNG] (
    [ma_nd] int NOT NULL IDENTITY,
    [ten_nd] nvarchar(50) NOT NULL,
    [capbac] nvarchar(30) NULL,
    [chucvu] nvarchar(40) NULL,
    [donvi] varchar(10) NOT NULL,
    [tinhtrang] tinyint NOT NULL,
    [ma_nhom] tinyint NOT NULL,
    [tendangnhap] varchar(30) NOT NULL,
    [tendangnhap_chuanhoa] varchar(30) NULL,
    [matkhau] varchar(200) NULL,
    [tem_baomat] varchar(64) NULL,
    [tem_dongbo] varchar(64) NULL,
    [khoa_den] datetimeoffset NULL,
    [cho_phep_khoa] bit NOT NULL,
    [so_lan_sai] int NOT NULL,
    CONSTRAINT [PK_NGUOIDUNG] PRIMARY KEY ([ma_nd]),
    CONSTRAINT [ck_nguoidung_tinhtrang] CHECK (tinhtrang IN (0, 1)),
    CONSTRAINT [fk_nguoidung_donvi] FOREIGN KEY ([donvi]) REFERENCES [DONVI] ([ma_donvi]) ON DELETE NO ACTION,
    CONSTRAINT [fk_nguoidung_nhomnd] FOREIGN KEY ([ma_nhom]) REFERENCES [NHOMND] ([ma_nhom]) ON DELETE NO ACTION
);
GO

CREATE TABLE [PHANQUYEN] (
    [ma_quyen] varchar(10) NOT NULL,
    [ma_nhom] tinyint NOT NULL,
    CONSTRAINT [PK_PHANQUYEN] PRIMARY KEY ([ma_quyen], [ma_nhom]),
    CONSTRAINT [fk_phanquyen_nhomnd] FOREIGN KEY ([ma_nhom]) REFERENCES [NHOMND] ([ma_nhom]) ON DELETE CASCADE,
    CONSTRAINT [fk_phanquyen_quyen] FOREIGN KEY ([ma_quyen]) REFERENCES [QUYEN] ([ma_quyen]) ON DELETE CASCADE
);
GO

CREATE TABLE [LSDANGNHAP] (
    [ma_lsdn] bigint NOT NULL IDENTITY,
    [thoigiandangnhap] datetime NOT NULL,
    [thoigiandangxuat] datetime NULL,
    [ma_nd] int NOT NULL,
    CONSTRAINT [PK_LSDANGNHAP] PRIMARY KEY ([ma_lsdn]),
    CONSTRAINT [fk_lsdangnhap_nguoidung] FOREIGN KEY ([ma_nd]) REFERENCES [NGUOIDUNG] ([ma_nd]) ON DELETE NO ACTION
);
GO

CREATE TABLE [NGUOIDUNG_CLAIM] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_NGUOIDUNG_CLAIM] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_NGUOIDUNG_CLAIM_NGUOIDUNG_UserId] FOREIGN KEY ([UserId]) REFERENCES [NGUOIDUNG] ([ma_nd]) ON DELETE CASCADE
);
GO

CREATE TABLE [NGUOIDUNG_DANGNHAP_NGOAI] (
    [LoginProvider] nvarchar(450) NOT NULL,
    [ProviderKey] nvarchar(450) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] int NOT NULL,
    CONSTRAINT [PK_NGUOIDUNG_DANGNHAP_NGOAI] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_NGUOIDUNG_DANGNHAP_NGOAI_NGUOIDUNG_UserId] FOREIGN KEY ([UserId]) REFERENCES [NGUOIDUNG] ([ma_nd]) ON DELETE CASCADE
);
GO

CREATE TABLE [NGUOIDUNG_TOKEN] (
    [UserId] int NOT NULL,
    [LoginProvider] nvarchar(450) NOT NULL,
    [Name] nvarchar(450) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_NGUOIDUNG_TOKEN] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_NGUOIDUNG_TOKEN_NGUOIDUNG_UserId] FOREIGN KEY ([UserId]) REFERENCES [NGUOIDUNG] ([ma_nd]) ON DELETE CASCADE
);
GO

CREATE TABLE [NHATKYHD] (
    [ma_nk] bigint NOT NULL IDENTITY,
    [ma_nd] int NULL,
    [thoigian] datetime NOT NULL,
    [hanhdong] nvarchar(40) NOT NULL,
    [ten_bang] varchar(30) NOT NULL,
    [ma_banghi] varchar(60) NULL,
    [giatri_cu] nvarchar(max) NULL,
    [giatri_moi] nvarchar(max) NULL,
    [ma_kiemtra] varbinary(32) NOT NULL,
    CONSTRAINT [PK_NHATKYHD] PRIMARY KEY ([ma_nk]),
    CONSTRAINT [fk_nhatkyhd_nguoidung] FOREIGN KEY ([ma_nd]) REFERENCES [NGUOIDUNG] ([ma_nd]) ON DELETE NO ACTION
);
GO

CREATE TABLE [RANGOAI] (
    [ma_rangoai] int NOT NULL IDENTITY,
    [ma_hv] varchar(12) NOT NULL,
    [loai_rangoai] tinyint NOT NULL,
    [ngay_dk] datetime NOT NULL,
    [thoigian_ra] datetime NOT NULL,
    [thoigian_vao] datetime NOT NULL,
    [diadiem_rn] nvarchar(200) NOT NULL,
    [lydo_rn] nvarchar(500) NOT NULL,
    [ch_c] nvarchar(50) NULL,
    [ch_tieudoan] nvarchar(50) NULL,
    [trangthai_duyet] tinyint NOT NULL,
    [ma_nd] int NOT NULL,
    [ten_nd] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_RANGOAI] PRIMARY KEY ([ma_rangoai]),
    CONSTRAINT [ck_rangoai_loai_rangoai] CHECK (loai_rangoai IN (1, 2)),
    CONSTRAINT [ck_rangoai_thoigian] CHECK (thoigian_vao > thoigian_ra),
    CONSTRAINT [ck_rangoai_trangthai_duyet] CHECK (trangthai_duyet BETWEEN 0 AND 5),
    CONSTRAINT [fk_rangoai_hocvien] FOREIGN KEY ([ma_hv]) REFERENCES [HOCVIEN] ([ma_hv]) ON DELETE NO ACTION,
    CONSTRAINT [fk_rangoai_nguoidung] FOREIGN KEY ([ma_nd]) REFERENCES [NGUOIDUNG] ([ma_nd]) ON DELETE NO ACTION
);
GO

CREATE TABLE [THINGOAINGU] (
    [so_congvan] varchar(20) NOT NULL,
    [ngay_qd] date NOT NULL,
    [donvi_denghi] varchar(10) NOT NULL,
    [chihuy_d] nvarchar(50) NULL,
    [thutruong_hocvien] nvarchar(50) NULL,
    [trangthai_duyet] tinyint NOT NULL,
    [ma_nd] int NOT NULL,
    [ten_nd] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_THINGOAINGU] PRIMARY KEY ([so_congvan]),
    CONSTRAINT [ck_thingoaingu_trangthai_duyet] CHECK (trangthai_duyet BETWEEN 0 AND 5),
    CONSTRAINT [fk_thingoaingu_donvi] FOREIGN KEY ([donvi_denghi]) REFERENCES [DONVI] ([ma_donvi]) ON DELETE NO ACTION,
    CONSTRAINT [fk_thingoaingu_nguoidung] FOREIGN KEY ([ma_nd]) REFERENCES [NGUOIDUNG] ([ma_nd]) ON DELETE NO ACTION
);
GO

CREATE TABLE [TRANHTHU] (
    [so_giaynp] varchar(15) NOT NULL,
    [ma_hv] varchar(12) NOT NULL,
    [ngaylap] datetime NOT NULL,
    [thoigian_nghi] datetime NOT NULL,
    [thoigian_traphep] datetime NOT NULL,
    [diadiem_tt] nvarchar(200) NOT NULL,
    [lydo_tt] nvarchar(500) NOT NULL,
    [ch_pheduyet] nvarchar(50) NULL,
    [ch_d] nvarchar(50) NULL,
    [thutruong_hv] nvarchar(50) NULL,
    [trangthai_duyet] tinyint NOT NULL,
    [ma_nd] int NOT NULL,
    [ten_nd] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_TRANHTHU] PRIMARY KEY ([so_giaynp]),
    CONSTRAINT [ck_tranhthu_thoigian] CHECK (thoigian_traphep > thoigian_nghi),
    CONSTRAINT [ck_tranhthu_trangthai_duyet] CHECK (trangthai_duyet BETWEEN 0 AND 5),
    CONSTRAINT [fk_tranhthu_hocvien] FOREIGN KEY ([ma_hv]) REFERENCES [HOCVIEN] ([ma_hv]) ON DELETE NO ACTION,
    CONSTRAINT [fk_tranhthu_nguoidung] FOREIGN KEY ([ma_nd]) REFERENCES [NGUOIDUNG] ([ma_nd]) ON DELETE NO ACTION
);
GO

CREATE TABLE [CT_THINGOAINGU] (
    [so_congvan] varchar(20) NOT NULL,
    [ma_hv] varchar(12) NOT NULL,
    [thoigian_di] datetime NOT NULL,
    [thoigian_ve] datetime NOT NULL,
    [diadiem] nvarchar(200) NOT NULL,
    CONSTRAINT [PK_CT_THINGOAINGU] PRIMARY KEY ([so_congvan], [ma_hv]),
    CONSTRAINT [ck_ct_thingoaingu_thoigian] CHECK (thoigian_ve > thoigian_di),
    CONSTRAINT [fk_ct_thingoaingu_hocvien] FOREIGN KEY ([ma_hv]) REFERENCES [HOCVIEN] ([ma_hv]) ON DELETE NO ACTION,
    CONSTRAINT [fk_ct_thingoaingu_thingoaingu] FOREIGN KEY ([so_congvan]) REFERENCES [THINGOAINGU] ([so_congvan]) ON DELETE CASCADE
);
GO

CREATE TABLE [CAPPHATGIAY] (
    [ma_lancap] int NOT NULL IDENTITY,
    [so_giay] varchar(12) NOT NULL,
    [so_giaynp] varchar(15) NULL,
    [ma_rangoai] int NULL,
    [nguoicap] nvarchar(50) NOT NULL,
    [thoigian_cap] datetime NOT NULL,
    [thoigian_thu] datetime NULL,
    CONSTRAINT [PK_CAPPHATGIAY] PRIMARY KEY ([ma_lancap]),
    CONSTRAINT [ck_capphatgiay_mot_don] CHECK ((ma_rangoai IS NULL AND so_giaynp IS NOT NULL) OR (ma_rangoai IS NOT NULL AND so_giaynp IS NULL)),
    CONSTRAINT [ck_capphatgiay_thoigian_thu] CHECK (thoigian_thu IS NULL OR thoigian_thu >= thoigian_cap),
    CONSTRAINT [fk_capphatgiay_giayravao] FOREIGN KEY ([so_giay]) REFERENCES [GIAYRAVAO] ([so_giay]) ON DELETE NO ACTION,
    CONSTRAINT [fk_capphatgiay_rangoai] FOREIGN KEY ([ma_rangoai]) REFERENCES [RANGOAI] ([ma_rangoai]) ON DELETE NO ACTION,
    CONSTRAINT [fk_capphatgiay_tranhthu] FOREIGN KEY ([so_giaynp]) REFERENCES [TRANHTHU] ([so_giaynp]) ON DELETE NO ACTION
);
GO

CREATE TABLE [LUOTRAVAO] (
    [ma_luot] int NOT NULL IDENTITY,
    [ma_lancap] int NULL,
    [so_congvan] varchar(20) NULL,
    [ma_hv] varchar(12) NOT NULL,
    [huongdi] tinyint NOT NULL,
    [thoigian_ghi] datetime NOT NULL,
    [nguoi_ghi] nvarchar(50) NOT NULL,
    [so_phutmuon] int NULL,
    CONSTRAINT [PK_LUOTRAVAO] PRIMARY KEY ([ma_luot]),
    CONSTRAINT [ck_luotravao_giayto] CHECK ((ma_lancap IS NOT NULL AND so_congvan IS NULL) OR (ma_lancap IS NULL AND so_congvan IS NOT NULL)),
    CONSTRAINT [ck_luotravao_huongdi] CHECK (huongdi IN (1, 2, 3)),
    CONSTRAINT [ck_luotravao_so_phutmuon] CHECK (so_phutmuon IS NULL OR so_phutmuon >= 0),
    CONSTRAINT [fk_luotravao_capphatgiay] FOREIGN KEY ([ma_lancap]) REFERENCES [CAPPHATGIAY] ([ma_lancap]) ON DELETE NO ACTION,
    CONSTRAINT [fk_luotravao_ct_thingoaingu] FOREIGN KEY ([so_congvan], [ma_hv]) REFERENCES [CT_THINGOAINGU] ([so_congvan], [ma_hv]) ON DELETE NO ACTION,
    CONSTRAINT [fk_luotravao_hocvien] FOREIGN KEY ([ma_hv]) REFERENCES [HOCVIEN] ([ma_hv]) ON DELETE NO ACTION
);
GO

CREATE TABLE [VIPHAM] (
    [ma_vipham] int NOT NULL IDENTITY,
    [ma_hv] varchar(12) NOT NULL,
    [ma_luotravao] int NULL,
    [ten_vipham] nvarchar(200) NOT NULL,
    [mucdo] tinyint NOT NULL,
    [ngay_ghinhan] datetime NOT NULL,
    [ma_nd] int NOT NULL,
    [ten_nd] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_VIPHAM] PRIMARY KEY ([ma_vipham]),
    CONSTRAINT [ck_vipham_mucdo] CHECK (mucdo BETWEEN 1 AND 3),
    CONSTRAINT [fk_vipham_hocvien] FOREIGN KEY ([ma_hv]) REFERENCES [HOCVIEN] ([ma_hv]) ON DELETE NO ACTION,
    CONSTRAINT [fk_vipham_luotravao] FOREIGN KEY ([ma_luotravao]) REFERENCES [LUOTRAVAO] ([ma_luot]) ON DELETE NO ACTION,
    CONSTRAINT [fk_vipham_nguoidung] FOREIGN KEY ([ma_nd]) REFERENCES [NGUOIDUNG] ([ma_nd]) ON DELETE NO ACTION
);
GO

CREATE INDEX [ix_capphatgiay_ma_rangoai] ON [CAPPHATGIAY] ([ma_rangoai]);
GO

CREATE INDEX [ix_capphatgiay_so_giaynp] ON [CAPPHATGIAY] ([so_giaynp]);
GO

CREATE UNIQUE INDEX [ux_capphatgiay_ve_chua_thu] ON [CAPPHATGIAY] ([so_giay]) WHERE thoigian_thu IS NULL;
GO

CREATE INDEX [ix_ct_thingoaingu_ma_hv] ON [CT_THINGOAINGU] ([ma_hv]);
GO

CREATE INDEX [ix_donvi_donvi_captren] ON [DONVI] ([donvi_captren]);
GO

CREATE INDEX [ix_giayravao_donvi_trangthai] ON [GIAYRAVAO] ([donvi], [trangthai_giay]);
GO

CREATE INDEX [IX_HOCVIEN_ma_capbac] ON [HOCVIEN] ([ma_capbac]);
GO

CREATE INDEX [IX_HOCVIEN_ma_chucvu] ON [HOCVIEN] ([ma_chucvu]);
GO

CREATE INDEX [ix_hocvien_ma_donvi] ON [HOCVIEN] ([ma_donvi]);
GO

CREATE INDEX [ix_hocvien_ten_hv] ON [HOCVIEN] ([ten_hv]);
GO

CREATE INDEX [ix_lsdangnhap_ma_nd_thoigian] ON [LSDANGNHAP] ([ma_nd], [thoigiandangnhap]);
GO

CREATE INDEX [IX_LUOTRAVAO_ma_hv] ON [LUOTRAVAO] ([ma_hv]);
GO

CREATE INDEX [ix_luotravao_thoigian_ghi] ON [LUOTRAVAO] ([thoigian_ghi]);
GO

CREATE UNIQUE INDEX [ux_luotravao_congvan_huongdi] ON [LUOTRAVAO] ([so_congvan], [ma_hv], [huongdi]) WHERE so_congvan IS NOT NULL;
GO

CREATE UNIQUE INDEX [ux_luotravao_lancap_huongdi] ON [LUOTRAVAO] ([ma_lancap], [huongdi]) WHERE ma_lancap IS NOT NULL;
GO

CREATE INDEX [ix_nguoidung_donvi] ON [NGUOIDUNG] ([donvi]);
GO

CREATE INDEX [IX_NGUOIDUNG_ma_nhom] ON [NGUOIDUNG] ([ma_nhom]);
GO

CREATE UNIQUE INDEX [ux_nguoidung_tendangnhap] ON [NGUOIDUNG] ([tendangnhap]);
GO

CREATE UNIQUE INDEX [ux_nguoidung_tendangnhap_chuanhoa] ON [NGUOIDUNG] ([tendangnhap_chuanhoa]) WHERE [tendangnhap_chuanhoa] IS NOT NULL;
GO

CREATE INDEX [IX_NGUOIDUNG_CLAIM_UserId] ON [NGUOIDUNG_CLAIM] ([UserId]);
GO

CREATE INDEX [IX_NGUOIDUNG_DANGNHAP_NGOAI_UserId] ON [NGUOIDUNG_DANGNHAP_NGOAI] ([UserId]);
GO

CREATE INDEX [ix_nhatkyhd_ma_nd_thoigian] ON [NHATKYHD] ([ma_nd], [thoigian]);
GO

CREATE INDEX [ix_nhatkyhd_thoigian] ON [NHATKYHD] ([thoigian]);
GO

CREATE INDEX [ix_phanquyen_ma_nhom] ON [PHANQUYEN] ([ma_nhom]);
GO

CREATE INDEX [ix_rangoai_hocvien_thoigian_ra] ON [RANGOAI] ([ma_hv], [thoigian_ra]);
GO

CREATE INDEX [IX_RANGOAI_ma_nd] ON [RANGOAI] ([ma_nd]);
GO

CREATE INDEX [ix_rangoai_trangthai_duyet] ON [RANGOAI] ([trangthai_duyet]);
GO

CREATE INDEX [IX_THINGOAINGU_donvi_denghi] ON [THINGOAINGU] ([donvi_denghi]);
GO

CREATE INDEX [IX_THINGOAINGU_ma_nd] ON [THINGOAINGU] ([ma_nd]);
GO

CREATE INDEX [ix_tranhthu_hocvien_thoigian_nghi] ON [TRANHTHU] ([ma_hv], [thoigian_nghi]);
GO

CREATE INDEX [IX_TRANHTHU_ma_nd] ON [TRANHTHU] ([ma_nd]);
GO

CREATE INDEX [ix_vipham_hocvien_ngay_ghinhan] ON [VIPHAM] ([ma_hv], [ngay_ghinhan]);
GO

CREATE INDEX [IX_VIPHAM_ma_luotravao] ON [VIPHAM] ([ma_luotravao]);
GO

CREATE INDEX [IX_VIPHAM_ma_nd] ON [VIPHAM] ([ma_nd]);
GO

CREATE INDEX [ix_vipham_ngay_ghinhan] ON [VIPHAM] ([ngay_ghinhan]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261207030037_KhoiTao', N'8.0.34');
GO

COMMIT;
GO

