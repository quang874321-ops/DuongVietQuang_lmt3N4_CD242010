
IF DB_ID(N'QuanLau') IS NULL CREATE DATABASE QuanLau;
GO
USE QuanLau;
GO
IF OBJECT_ID(N'NHAN_VIEN') IS NULL
BEGIN
    CREATE TABLE NHAN_VIEN (
        MaNV varchar(10) PRIMARY KEY,
        HoTen nvarchar(100) NOT NULL,
        NamSinh int NULL);
    CREATE TABLE PHAN_CONG_CHAM_CONG (
        MaChamCong int IDENTITY PRIMARY KEY,
        MaNV varchar(10) NOT NULL REFERENCES NHAN_VIEN(MaNV),
        NgayLamViec date NOT NULL DEFAULT GETDATE(),
        GioLam decimal(5,2) NOT NULL,
        GioOTDuyet decimal(5,2) NOT NULL,
        SoGioQuyDoiGLV decimal(6,2) NOT NULL);
    CREATE TABLE BAN (
        MaBan int PRIMARY KEY,
        TrangThai nvarchar(30) NOT NULL DEFAULT N'Trống');
    CREATE TABLE MON_AN (
        MaMon int PRIMARY KEY,
        TenMon nvarchar(100) NOT NULL,
        DonGia decimal(18,0) NOT NULL);
    CREATE TABLE NGUYEN_LIEU (
        MaNL int PRIMARY KEY,
        TenNL nvarchar(100) NOT NULL,
        DonVi nvarchar(20) NOT NULL,
        SoLuongTon decimal(18,3) NOT NULL);
    CREATE TABLE DINH_MUC (
        MaMon int NOT NULL REFERENCES MON_AN(MaMon),
        MaNL int NOT NULL REFERENCES NGUYEN_LIEU(MaNL),
        SoLuong decimal(18,3) NOT NULL,
        PRIMARY KEY (MaMon, MaNL));
    CREATE TABLE GOI_MON (
        MaGoi int IDENTITY PRIMARY KEY,
        MaBan int NOT NULL REFERENCES BAN(MaBan),
        MaMon int NOT NULL REFERENCES MON_AN(MaMon),
        SoLuong int NOT NULL,
        DonGia decimal(18,0) NOT NULL,
        DaThanhToan bit NOT NULL DEFAULT 0);

    INSERT NHAN_VIEN (MaNV, HoTen) VALUES
        ('NV01', N'Dương Việt Quang'), ('NV02', N'Vũ Danh Sơn'),
        ('NV03', N'Cao Văn Nghĩa'), ('NV04', N'Nguyễn Công Huy');
    INSERT BAN (MaBan) VALUES (1), (2), (3), (4);
    INSERT MON_AN VALUES (1, N'Combo Lẩu Bò', 599000), (2, N'Ba chỉ bò Mỹ', 129000),
        (3, N'Nước lẩu Thái', 99000), (4, N'Coca Cola', 20000);
    INSERT NGUYEN_LIEU VALUES (1, N'Thịt ba chỉ bò Mỹ', N'Kg', 40),
        (2, N'Cốt lẩu Thái Tomyum', N'Lít', 50), (3, N'Coca Cola lon', N'Lon', 100);
    -- Định mức mẫu, sửa lại cho đúng với quán
    INSERT DINH_MUC VALUES (1,1,0.4), (1,2,1.5), (2,1,0.2), (3,2,1.5), (4,3,1);
END
GO
