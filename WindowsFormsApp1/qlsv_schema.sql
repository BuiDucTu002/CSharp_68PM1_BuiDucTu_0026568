-- Schema and sample data for database 'qlsv' (SQL Server)
-- Creates tables: Lop and SinhVien

IF DB_ID('qlsv') IS NULL
    CREATE DATABASE qlsv;
GO

USE qlsv;
GO

-- Table Lop (Lớp học)
IF OBJECT_ID('dbo.Lop', 'U') IS NOT NULL
    DROP TABLE dbo.Lop;
GO

CREATE TABLE dbo.Lop
(
    Id INT IDENTITY(1,1) PRIMARY KEY,         -- Mã ID (khóa chính, tự tăng)
    MaLop NVARCHAR(50) NOT NULL UNIQUE,       -- Mã lớp (chuỗi, duy nhất)
    TenLop NVARCHAR(200) NOT NULL,            -- Tên lớp
    GhiChu NVARCHAR(500) NULL                 -- Ghi chú
);
GO

-- Table SinhVien (Sinh viên)
IF OBJECT_ID('dbo.SinhVien', 'U') IS NOT NULL
    DROP TABLE dbo.SinhVien;
GO

CREATE TABLE dbo.SinhVien
(
    MaSV NVARCHAR(20) NOT NULL PRIMARY KEY,   -- Mã sinh viên (khóa chính)
    HoTen NVARCHAR(200) NOT NULL,             -- Họ và tên
    GioiTinh NVARCHAR(20) NULL,               -- Giới tính (ví dụ 'Nam'/'Nữ')
    NgaySinh DATE NULL,                       -- Ngày sinh
    LopId INT NULL,                           -- Tham chiếu tới Lop.Id
    Lop NVARCHAR(50) NULL,                    -- Mã lớp (duy trì cột văn bản để tương thích với UI hiện tại)
    CONSTRAINT FK_SinhVien_Lop FOREIGN KEY (LopId) REFERENCES dbo.Lop(Id) ON DELETE SET NULL
);
GO

-- Index hỗ trợ tìm kiếm theo tên
IF NOT EXISTS (SELECT name FROM sys.indexes WHERE name = 'IX_SinhVien_HoTen' AND object_id = OBJECT_ID('dbo.SinhVien'))
    CREATE INDEX IX_SinhVien_HoTen ON dbo.SinhVien(HoTen);
GO

-- Sample data for Lop
INSERT INTO dbo.Lop (MaLop, TenLop, GhiChu) VALUES
('CTK40', N'Ứng dụng phần mềm - K40', N'Khóa 40 - PC'),
('CTK41', N'Ứng dụng phần mềm - K41', N'Khóa 41 - PC');
GO

-- Insert sample students referencing Lop and also fill Lop column with MaLop
INSERT INTO dbo.SinhVien (MaSV, HoTen, GioiTinh, NgaySinh, LopId, Lop) VALUES
('0026568', N'Bùi Đức Tú', N'Nam', '2002-05-15', 1, 'CTK40'),
('0027000', N'Nguyễn Văn A', N'Nam', '2002-08-20', 2, 'CTK41'),
('0027001', N'Trần Thị B', N'Nữ', '2003-02-01', 1, 'CTK40');
GO

-- Verify data
SELECT TOP 10 * FROM dbo.Lop;
SELECT TOP 10 * FROM dbo.SinhVien;
GO

-- Notes:
-- 1) App.config DefaultConnection should point to this server and Initial Catalog=qlsv.
-- 2) The SinhVien table contains both LopId (FK) and Lop (MaLop string) so existing UI queries
--    that select the Lop column continue to work. If you prefer to use LopId only, update UI SQL accordingly.
