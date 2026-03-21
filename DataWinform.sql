USE QuanLySinhVien
GO

IF OBJECT_ID('SinhVien', 'U') IS NOT NULL
    DROP TABLE SinhVien
GO

IF OBJECT_ID('LopHoc', 'U') IS NOT NULL
    DROP TABLE LopHoc
GO
IF OBJECT_ID('Nganh', 'U') IS NOT NULL
    DROP TABLE Nganh
GO

CREATE TABLE Nganh
(
    MaNganh NVARCHAR(20) PRIMARY KEY,
    TenNganh NVARCHAR(100)
)
CREATE TABLE LopHoc
(
    MaLop NVARCHAR(20) PRIMARY KEY,
    TenLop NVARCHAR(100) NOT NULL,
    NganhHoc NVARCHAR(100) NOT NULL,
    SoLuongSinhVien INT,
    Khoa NVARCHAR(50),
    GiaoVienChuNhiem NVARCHAR(100)
)
GO

CREATE TABLE SinhVien
(
    MaSV NVARCHAR(20) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    Lop NVARCHAR(20),
    SoDienThoai NVARCHAR(20),
    NganhHoc NVARCHAR(100),
    GioiTinh NVARCHAR(10),
    CONSTRAINT FK_SinhVien_LopHoc
        FOREIGN KEY (Lop) REFERENCES LopHoc(MaLop)
)
GO

INSERT INTO LopHoc (MaLop, TenLop, NganhHoc, SoLuongSinhVien, Khoa, GiaoVienChuNhiem)
VALUES
(N'CNTT01', N'Công nghệ thông tin 1', N'Công nghệ thông tin', 45, N'K18', N'Nguyễn Văn An'),
(N'CNTT02', N'Công nghệ thông tin 2', N'Công nghệ thông tin', 42, N'K18', N'Trần Thị Mai'),
(N'KT01',   N'Kế toán 1',             N'Kế toán',             40, N'K18', N'Lê Văn Bình'),
(N'QTKD01', N'Quản trị kinh doanh 1', N'Quản trị kinh doanh', 38, N'K18', N'Phạm Thị Hoa')
GO

INSERT INTO SinhVien (MaSV, HoTen, Lop, SoDienThoai, NganhHoc, GioiTinh)
VALUES
(N'SV001', N'Nguyễn Minh Đức',  N'CNTT01', N'0912345671', N'Công nghệ thông tin', N'Nam'),
(N'SV002', N'Trần Thu Hà',      N'CNTT01', N'0912345672', N'Công nghệ thông tin', N'Nữ'),
(N'SV003', N'Lê Hoàng Nam',     N'CNTT02', N'0912345673', N'Công nghệ thông tin', N'Nam'),
(N'SV006', N'Nguyễn Khánh Linh',N'QTKD01', N'0912345676', N'Quản trị kinh doanh', N'Nữ'),
(N'SV004', N'Phạm Ngọc Anh',    N'CNTT02', N'0912345674', N'Công nghệ thông tin', N'Nữ'),
(N'SV005', N'Đỗ Thanh Tùng',    N'KT01',   N'0912345675', N'Kế toán',             N'Nam'),
(N'SV007', N'Nguyễn Khánh',N'QTKD01', N'0912345676', N'Quản trị kinh doanh', N'Nữ')
GO
INSERT INTO Nganh VALUES
('CNTT', N'Công nghệ thông tin'),
('KT', N'Kế toán'),
('QTKD', N'Quản trị kinh doanh')
GO
SELECT * FROM LopHoc
SELECT * FROM SinhVien
SELECT * FROM Nganh