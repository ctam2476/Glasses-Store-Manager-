-- SCRIPT KHỞI TẠO CƠ SỞ DỮ LIỆU QUẢN LÝ CỬA HÀNG MẮT KÍNH
-- Hệ quản trị cơ sở dữ liệu: SQL Server

USE master;
GO

IF EXISTS (SELECT * FROM sys.databases WHERE name = 'GlassesStoreDB')
BEGIN
    ALTER DATABASE GlassesStoreDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE GlassesStoreDB;
END
GO

CREATE DATABASE GlassesStoreDB;
GO

USE GlassesStoreDB;
GO

-- ==========================================
-- 1. THIẾT KẾ CƠ SỞ DỮ LIỆU (13 BẢNG VÀ CÁC RÀNG BUỘC)
-- ==========================================

-- Bảng 2. LOAIKINH (Tạo trước để KINH tham chiếu)
CREATE TABLE LOAIKINH (
    MaLoaiKinh VARCHAR(20) NOT NULL,
    TenLoaiKinh NVARCHAR(100) NOT NULL,
    Attribute NVARCHAR(250) NULL,
    TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Hoạt động',
    
    CONSTRAINT PK_LOAIKINH PRIMARY KEY (MaLoaiKinh),
    CONSTRAINT CHK_LOAIKINH_TrangThai CHECK (TrangThai IN (N'Hoạt động', N'Ngưng hoạt động'))
);
GO

-- Bảng 3. THUONGHIEU (Tạo trước để KINH tham chiếu)
CREATE TABLE THUONGHIEU (
    MaThuongHieu VARCHAR(20) NOT NULL,
    TenThuongHieu NVARCHAR(100) NOT NULL,
    XuatXu NVARCHAR(100) NULL,
    PhanKhuc NVARCHAR(50) NULL,
    TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Hoạt động',
    
    CONSTRAINT PK_THUONGHIEU PRIMARY KEY (MaThuongHieu),
    CONSTRAINT CHK_THUONGHIEU_TrangThai CHECK (TrangThai IN (N'Hoạt động', N'Ngưng hoạt động'))
);
GO

-- Bảng 1. KINH
CREATE TABLE KINH (
    MaKinh VARCHAR(20) NOT NULL,
    MaModel VARCHAR(50) NOT NULL,
    KieuDang NVARCHAR(100) NULL,
    MauSac NVARCHAR(50) NULL,
    ChatLieuKhung NVARCHAR(100) NULL,
    KichThuoc NVARCHAR(50) NULL,
    GiaCa DECIMAL(18, 2) NOT NULL DEFAULT 0,
    TonKho INT NOT NULL DEFAULT 0,
    MaThuongHieu VARCHAR(20) NULL,
    MaLoaiKinh VARCHAR(20) NULL,
    TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Kinh doanh',
    
    CONSTRAINT PK_KINH PRIMARY KEY (MaKinh),
    CONSTRAINT UQ_KINH_MaModel UNIQUE (MaModel),
    CONSTRAINT FK_KINH_THUONGHIEU FOREIGN KEY (MaThuongHieu) REFERENCES THUONGHIEU(MaThuongHieu) ON DELETE SET NULL,
    CONSTRAINT FK_KINH_LOAIKINH FOREIGN KEY (MaLoaiKinh) REFERENCES LOAIKINH(MaLoaiKinh) ON DELETE SET NULL,
    CONSTRAINT CHK_KINH_GiaCa CHECK (GiaCa >= 0),
    CONSTRAINT CHK_KINH_TonKho CHECK (TonKho >= 0),
    CONSTRAINT CHK_KINH_TrangThai CHECK (TrangThai IN (N'Kinh doanh', N'Ngừng kinh doanh', N'Hết hàng'))
);
GO

-- Bảng 4. NHACUNGCAP
CREATE TABLE NHACUNGCAP (
    MaNCC VARCHAR(20) NOT NULL,
    TenNCC NVARCHAR(200) NOT NULL,
    SoDienThoai VARCHAR(15) NULL,
    DiaChi NVARCHAR(250) NULL,
    Email VARCHAR(100) NULL,
    TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Hoạt động',
    
    CONSTRAINT PK_NHACUNGCAP PRIMARY KEY (MaNCC),
    CONSTRAINT UQ_NHACUNGCAP_SoDienThoai UNIQUE (SoDienThoai),
    CONSTRAINT UQ_NHACUNGCAP_Email UNIQUE (Email),
    CONSTRAINT CHK_NHACUNGCAP_TrangThai CHECK (TrangThai IN (N'Hoạt động', N'Ngưng hợp tác'))
);
GO

-- Bảng 8. NHANVIEN
CREATE TABLE NHANVIEN (
    MaNV VARCHAR(20) NOT NULL,
    TenNV NVARCHAR(100) NOT NULL,
    SoDienThoai VARCHAR(15) NULL,
    ChucVu NVARCHAR(50) NULL,
    Luong DECIMAL(18, 2) NOT NULL DEFAULT 0,
    NgayVaoLam DATE NOT NULL DEFAULT GETDATE(),
    TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Đang làm việc',
    MatKhau VARCHAR(100) NOT NULL DEFAULT '123456', -- Cột bổ sung để đăng nhập ứng dụng C#
    
    CONSTRAINT PK_NHANVIEN PRIMARY KEY (MaNV),
    CONSTRAINT UQ_NHANVIEN_SoDienThoai UNIQUE (SoDienThoai),
    CONSTRAINT CHK_NHANVIEN_Luong CHECK (Luong >= 0),
    CONSTRAINT CHK_NHANVIEN_TrangThai CHECK (TrangThai IN (N'Đang làm việc', N'Đã nghỉ việc'))
);
GO

-- Bảng 5. PHIEUNHAP
CREATE TABLE PHIEUNHAP (
    MaPN VARCHAR(20) NOT NULL,
    NgayNhap DATETIME NOT NULL DEFAULT GETDATE(),
    MaNV VARCHAR(20) NULL,
    MaNCC VARCHAR(20) NULL,
    TongTien DECIMAL(18, 2) NOT NULL DEFAULT 0,
    TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Hoàn thành',
    
    CONSTRAINT PK_PHIEUNHAP PRIMARY KEY (MaPN),
    CONSTRAINT FK_PHIEUNHAP_NHANVIEN FOREIGN KEY (MaNV) REFERENCES NHANVIEN(MaNV) ON DELETE SET NULL,
    CONSTRAINT FK_PHIEUNHAP_NHACUNGCAP FOREIGN KEY (MaNCC) REFERENCES NHACUNGCAP(MaNCC) ON DELETE SET NULL,
    CONSTRAINT CHK_PHIEUNHAP_TongTien CHECK (TongTien >= 0),
    CONSTRAINT CHK_PHIEUNHAP_TrangThai CHECK (TrangThai IN (N'Yêu cầu', N'Đang nhập', N'Hoàn thành', N'Hủy'))
);
GO

-- Bảng 6. CTPHIEUNHAP
CREATE TABLE CTPHIEUNHAP (
    MaPN VARCHAR(20) NOT NULL,
    MaKinh VARCHAR(20) NOT NULL,
    SoLuong INT NOT NULL DEFAULT 1,
    DonGiaNhap DECIMAL(18, 2) NOT NULL DEFAULT 0,
    TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Hoạt động',
    
    CONSTRAINT PK_CTPHIEUNHAP PRIMARY KEY (MaPN, MaKinh),
    CONSTRAINT FK_CTPHIEUNHAP_PHIEUNHAP FOREIGN KEY (MaPN) REFERENCES PHIEUNHAP(MaPN) ON DELETE CASCADE,
    CONSTRAINT FK_CTPHIEUNHAP_KINH FOREIGN KEY (MaKinh) REFERENCES KINH(MaKinh),
    CONSTRAINT CHK_CTPHIEUNHAP_SoLuong CHECK (SoLuong > 0),
    CONSTRAINT CHK_CTPHIEUNHAP_DonGiaNhap CHECK (DonGiaNhap >= 0),
    CONSTRAINT CHK_CTPHIEUNHAP_TrangThai CHECK (TrangThai IN (N'Hoạt động', N'Hủy'))
);
GO

-- Bảng 7. KHACHHANG
CREATE TABLE KHACHHANG (
    MaKH VARCHAR(20) NOT NULL,
    TenKH NVARCHAR(100) NOT NULL,
    SoDienThoai VARCHAR(15) NULL,
    Email VARCHAR(100) NULL,
    NgayDangKy DATE NOT NULL DEFAULT GETDATE(),
    DiemTichLuy INT NOT NULL DEFAULT 0,
    TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Hoạt động',
    
    CONSTRAINT PK_KHACHHANG PRIMARY KEY (MaKH),
    CONSTRAINT UQ_KHACHHANG_SoDienThoai UNIQUE (SoDienThoai),
    CONSTRAINT UQ_KHACHHANG_Email UNIQUE (Email),
    CONSTRAINT CHK_KHACHHANG_DiemTichLuy CHECK (DiemTichLuy >= 0),
    CONSTRAINT CHK_KHACHHANG_TrangThai CHECK (TrangThai IN (N'Hoạt động', N'Khóa'))
);
GO

-- Bảng 12. KHUYENMAI (Tạo trước để HOADON tham chiếu)
CREATE TABLE KHUYENMAI (
    MaKM VARCHAR(20) NOT NULL,
    TenKM NVARCHAR(100) NOT NULL,
    PhanTramGiam DECIMAL(5, 2) NOT NULL DEFAULT 0,
    NgayBatDau DATE NOT NULL,
    NgayKetThuc DATE NOT NULL,
    TrangThaiKM NVARCHAR(50) NOT NULL DEFAULT N'Đang diễn ra',
    TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Hoạt động',
    
    CONSTRAINT PK_KHUYENMAI PRIMARY KEY (MaKM),
    CONSTRAINT CHK_KHUYENMAI_PhanTram CHECK (PhanTramGiam >= 0 AND PhanTramGiam <= 100),
    CONSTRAINT CHK_KHUYENMAI_Ngay CHECK (NgayKetThuc >= NgayBatDau),
    CONSTRAINT CHK_KHUYENMAI_TrangThaiKM CHECK (TrangThaiKM IN (N'Sắp diễn ra', N'Đang diễn ra', N'Đã kết thúc')),
    CONSTRAINT CHK_KHUYENMAI_TrangThai CHECK (TrangThai IN (N'Hoạt động', N'Hủy bỏ'))
);
GO

-- Bảng 9. HOADON
CREATE TABLE HOADON (
    MaHoaDon VARCHAR(20) NOT NULL,
    MaKH VARCHAR(20) NULL,
    MaNV VARCHAR(20) NULL,
    MaKM VARCHAR(20) NULL,
    NgayLap DATETIME NOT NULL DEFAULT GETDATE(),
    TongTien DECIMAL(18, 2) NOT NULL DEFAULT 0,
    TrangThaiThanhToan NVARCHAR(50) NOT NULL DEFAULT N'Chưa thanh toán',
    GhiChu NVARCHAR(250) NULL,
    TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Hoạt động',
    
    CONSTRAINT PK_HOADON PRIMARY KEY (MaHoaDon),
    CONSTRAINT FK_HOADON_KHACHHANG FOREIGN KEY (MaKH) REFERENCES KHACHHANG(MaKH) ON DELETE SET NULL,
    CONSTRAINT FK_HOADON_NHANVIEN FOREIGN KEY (MaNV) REFERENCES NHANVIEN(MaNV) ON DELETE SET NULL,
    CONSTRAINT FK_HOADON_KHUYENMAI FOREIGN KEY (MaKM) REFERENCES KHUYENMAI(MaKM) ON DELETE SET NULL,
    CONSTRAINT CHK_HOADON_TongTien CHECK (TongTien >= 0),
    CONSTRAINT CHK_HOADON_TrangThaiThanhToan CHECK (TrangThaiThanhToan IN (N'Chưa thanh toán', N'Đã thanh toán', N'Hủy thanh toán')),
    CONSTRAINT CHK_HOADON_TrangThai CHECK (TrangThai IN (N'Hoạt động', N'Hủy'))
);
GO

-- Bảng 10. CHITIETHOADON
CREATE TABLE CHITIETHOADON (
    MaHoaDon VARCHAR(20) NOT NULL,
    MaKinh VARCHAR(20) NOT NULL,
    SoLuong INT NOT NULL DEFAULT 1,
    DonGia DECIMAL(18, 2) NOT NULL DEFAULT 0,
    ThanhTien DECIMAL(18, 2) NOT NULL DEFAULT 0,
    TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Hoạt động',
    
    CONSTRAINT PK_CHITIETHOADON PRIMARY KEY (MaHoaDon, MaKinh),
    CONSTRAINT FK_CHITIETHOADON_HOADON FOREIGN KEY (MaHoaDon) REFERENCES HOADON(MaHoaDon) ON DELETE CASCADE,
    CONSTRAINT FK_CHITIETHOADON_KINH FOREIGN KEY (MaKinh) REFERENCES KINH(MaKinh),
    CONSTRAINT CHK_CHITIETHOADON_SoLuong CHECK (SoLuong > 0),
    CONSTRAINT CHK_CHITIETHOADON_DonGia CHECK (DonGia >= 0),
    CONSTRAINT CHK_CHITIETHOADON_ThanhTien CHECK (ThanhTien >= 0),
    CONSTRAINT CHK_CHITIETHOADON_TrangThai CHECK (TrangThai IN (N'Hoạt động', N'Trả hàng'))
);
GO

-- Bảng 11. THANHTOAN
CREATE TABLE THANHTOAN (
    MaTT VARCHAR(20) NOT NULL,
    MaHoaDon VARCHAR(20) NOT NULL,
    NgayTT DATETIME NOT NULL DEFAULT GETDATE(),
    HinhThucTT NVARCHAR(50) NOT NULL DEFAULT N'Tiền mặt',
    SoTien DECIMAL(18, 2) NOT NULL DEFAULT 0,
    TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Thành công',
    
    CONSTRAINT PK_THANHTOAN PRIMARY KEY (MaTT),
    CONSTRAINT FK_THANHTOAN_HOADON FOREIGN KEY (MaHoaDon) REFERENCES HOADON(MaHoaDon) ON DELETE CASCADE,
    CONSTRAINT CHK_THANHTOAN_SoTien CHECK (SoTien >= 0),
    CONSTRAINT CHK_THANHTOAN_HinhThuc CHECK (HinhThucTT IN (N'Tiền mặt', N'Chuyển khoản', N'Thẻ tín dụng')),
    CONSTRAINT CHK_THANHTOAN_TrangThai CHECK (TrangThai IN (N'Thành công', N'Thất bại', N'Đang xử lý'))
);
GO

-- Bảng 13. BAOHANH
CREATE TABLE BAOHANH (
    MaBaoHanh VARCHAR(20) NOT NULL,
    MaHoaDon VARCHAR(20) NOT NULL,
    MaKinh VARCHAR(20) NOT NULL,
    NgayBatDau DATE NOT NULL DEFAULT GETDATE(),
    NgayKetThuc DATE NOT NULL,
    TrangThaiBH NVARCHAR(50) NOT NULL DEFAULT N'Còn hạn',
    TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Hoạt động',
    
    CONSTRAINT PK_BAOHANH PRIMARY KEY (MaBaoHanh),
    CONSTRAINT FK_BAOHANH_HOADON_KINH FOREIGN KEY (MaHoaDon, MaKinh) REFERENCES CHITIETHOADON(MaHoaDon, MaKinh) ON DELETE CASCADE,
    CONSTRAINT CHK_BAOHANH_Ngay CHECK (NgayKetThuc >= NgayBatDau),
    CONSTRAINT CHK_BAOHANH_TrangThaiBH CHECK (TrangThaiBH IN (N'Còn hạn', N'Hết hạn', N'Từ chối bảo hành')),
    CONSTRAINT CHK_BAOHANH_TrangThai CHECK (TrangThai IN (N'Hoạt động', N'Hủy'))
);
GO

-- ==========================================
-- 2. DỮ LIỆU MẪU ĐỂ CHẠY THỬ
-- ==========================================

INSERT INTO LOAIKINH (MaLoaiKinh, TenLoaiKinh, Attribute, TrangThai) VALUES
('LK001', N'Kính cận', N'Độ cận từ 0.5 - 10 diop', N'Hoạt động'),
('LK002', N'Kính râm', N'Kính chống tia UV400', N'Hoạt động'),
('LK003', N'Kính lão', N'Độ viễn từ 1.0 - 4.0 diop', N'Hoạt động'),
('LK004', N'Kính thể thao', N'Chống bụi, ôm sát khuôn mặt', N'Hoạt động'),
('LK005', N'Kính trẻ em', N'Khung dẻo, an toàn cho bé', N'Hoạt động');

INSERT INTO THUONGHIEU (MaThuongHieu, TenThuongHieu, XuatXu, PhanKhuc, TrangThai) VALUES
('TH001', 'Ray-Ban', 'USA', N'Cao cấp', N'Hoạt động'),
('TH002', 'Gucci', 'Italy', N'Xa xỉ', N'Hoạt động'),
('TH003', 'Oakley', 'USA', N'Trung cấp', N'Hoạt động'),
('TH004', 'Gentle Monster', N'Hàn Quốc', N'Cao cấp', N'Hoạt động'),
('TH005', 'Essilor', 'France', N'Trung cấp', N'Hoạt động');

INSERT INTO KINH (MaKinh, MaModel, KieuDang, MauSac, ChatLieuKhung, KichThuoc, GiaCa, TonKho, MaThuongHieu, MaLoaiKinh, TrangThai) VALUES
('K001', 'RB3025-L0205', N'Phi công (Aviator)', N'Vàng kim', N'Hợp kim Titan', '58-14-135', 3500000, 15, 'TH001', 'LK002', N'Kinh doanh'),
('K002', 'GG0061S-001', N'Tròn cổ điển', N'Đen bóng', N'Acetate cao cấp', '52-20-140', 8500000, 8, 'TH002', 'LK002', N'Kinh doanh'),
('K003', 'OK9206-01', N'Thể thao nửa viền', N'Trắng xanh', N'Nhựa O-Matter', '60-15-130', 4200000, 20, 'TH003', 'LK004', N'Kinh doanh'),
('K004', 'GM-SOUTH-SIDE', N'Vuông thời trang', N'Trong suốt', N'Acetate', '48-22-145', 5600000, 12, 'TH004', 'LK001', N'Kinh doanh'),
('K005', 'ES-CRIZAL-01', N'Không viền (Khoan)', N'Bạc', N'Titan dẻo', '54-18-140', 1800000, 50, 'TH005', 'LK001', N'Kinh doanh'),
('K006', 'KID-FLEX-02', N'Chữ nhật dẻo', N'Hồng pastel', N'Silicon dẻo', '44-16-120', 650000, 25, 'TH005', 'LK005', N'Kinh doanh');

INSERT INTO NHACUNGCAP (MaNCC, TenNCC, SoDienThoai, DiaChi, Email, TrangThai) VALUES
('NCC01', N'Công ty CP Mắt Kính Sài Gòn', '02838356789', N'120 Nguyễn Trãi, Quận 1, TP. HCM', 'contact@saigoneyewear.com', N'Hoạt động'),
('NCC02', N'Nhà phân phối Mắt kính Hải Nhãn', '02439328888', N'45 Tràng Tiền, Hoàn Kiếm, Hà Nội', 'sales@hainhan.vn', N'Hoạt động'),
('NCC03', N'Tập đoàn Essilor Việt Nam', '02839101010', N'Lầu 10, Bitexco, Quận 1, TP. HCM', 'info@essilor.com.vn', N'Hoạt động');

INSERT INTO NHANVIEN (MaNV, TenNV, SoDienThoai, ChucVu, Luong, NgayVaoLam, TrangThai, MatKhau) VALUES
('NV01', N'Phạm Chí Tâm', '0901234567', N'Quản lý', 15000000, '2024-01-15', N'Đang làm việc', 'admin123'),
('NV02', N'Trần Thị Bình', '0912345678', N'Nhân viên bán hàng', 8000000, '2024-06-10', N'Đang làm việc', 'staff123'),
('NV03', N'Lê Hoàng Nam', '0987654321', N'Kỹ thuật viên đo mắt', 10000000, '2024-08-01', N'Đang làm việc', 'tech123');

INSERT INTO KHACHHANG (MaKH, TenKH, SoDienThoai, Email, NgayDangKy, DiemTichLuy, TrangThai) VALUES
('KH001', N'Phạm Minh Tuấn', '0933445566', 'tuan.pham@gmail.com', '2025-01-10', 35, N'Hoạt động'),
('KH002', N'Hoàng Lệ Thu', '0944556677', 'thuhuang@yahoo.com', '2025-02-14', 120, N'Hoạt động'),
('KH003', N'Đỗ Quốc Hùng', '0955667788', 'hungdo.q@outlook.com', '2025-03-20', 0, N'Hoạt động'),
('KH004', N'Vũ Thị Hương', '0966778899', 'huongvu99@gmail.com', '2025-05-01', 8, N'Hoạt động');

INSERT INTO KHUYENMAI (MaKM, TenKM, PhanTramGiam, NgayBatDau, NgayKetThuc, TrangThaiKM, TrangThai) VALUES
('KM_SUMMER26', N'Khuyến mãi hè rực rỡ', 10.00, '2026-05-01', '2026-08-31', N'Đang diễn ra', N'Hoạt động'),
('KM_NEWVIP', N'Giảm giá khách hàng VIP', 15.00, '2026-01-01', '2026-12-31', N'Đang diễn ra', N'Hoạt động'),
('KM_GRANDOPEN', N'Mừng khai trương cửa hàng', 20.00, '2025-01-01', '2025-02-28', N'Đã kết thúc', N'Hoạt động'),
('KM_NONE', N'Không giảm giá', 0.00, '2020-01-01', '2030-12-31', N'Đang diễn ra', N'Hoạt động');
GO

-- ==========================================
-- 3. CÁC ĐỐI TƯỢNG HỆ QUẢN TRỊ CSDL NÂNG CAO
-- ==========================================

-- ------------------------------------------
-- A. 5 FUNCTIONS
-- ------------------------------------------

-- 1. fn_TinhTongTienHoaDon
-- Tính tổng tiền của hóa đơn sau khi đã giảm giá dựa trên bảng khuyến mãi
CREATE FUNCTION fn_TinhTongTienHoaDon (@MaHoaDon VARCHAR(20))
RETURNS DECIMAL(18, 2)
AS
BEGIN
    DECLARE @TongTien DECIMAL(18, 2) = 0;
    DECLARE @PhanTramGiam DECIMAL(5, 2) = 0;
    DECLARE @MaKM VARCHAR(20);

    -- Lấy mã khuyến mãi áp dụng cho hóa đơn
    SELECT @MaKM = MaKM FROM HOADON WHERE MaHoaDon = @MaHoaDon;
    
    -- Lấy phần trăm giảm giá của khuyến mãi
    IF @MaKM IS NOT NULL
    BEGIN
        SELECT @PhanTramGiam = PhanTramGiam FROM KHUYENMAI WHERE MaKM = @MaKM AND TrangThai = N'Hoạt động';
    END

    -- Tính tổng tiền từ chi tiết hóa đơn
    SELECT @TongTien = SUM(ThanhTien)
    FROM CHITIETHOADON
    WHERE MaHoaDon = @MaHoaDon AND TrangThai = N'Hoạt động';

    IF @TongTien IS NULL SET @TongTien = 0;

    -- Trừ đi phần trăm giảm giá
    SET @TongTien = @TongTien * (1.00 - (@PhanTramGiam / 100.00));

    RETURN @TongTien;
END;
GO

-- 2. fn_KiemTraThoiHanBaoHanh
-- Kiểm tra xem thẻ bảo hành của một hóa đơn cho một kính còn hiệu lực không
CREATE FUNCTION fn_KiemTraThoiHanBaoHanh (@MaBaoHanh VARCHAR(20))
RETURNS NVARCHAR(50)
AS
BEGIN
    DECLARE @TrangThai NVARCHAR(50) = N'Hết hạn';
    DECLARE @NgayKetThuc DATE;
    DECLARE @TrangThaiBH NVARCHAR(50);

    SELECT @NgayKetThuc = NgayKetThuc, @TrangThaiBH = TrangThaiBH 
    FROM BAOHANH 
    WHERE MaBaoHanh = @MaBaoHanh AND TrangThai = N'Hoạt động';

    IF @TrangThaiBH = N'Từ chối bảo hành'
    BEGIN
        SET @TrangThai = N'Từ chối bảo hành';
    END
    ELSE IF @NgayKetThuc >= CAST(GETDATE() AS DATE)
    BEGIN
        SET @TrangThai = N'Còn hạn';
    END

    RETURN @TrangThai;
END;
GO

-- 3. fn_LayDiemTichLuyKH
-- Lấy điểm tích lũy của khách hàng
CREATE FUNCTION fn_LayDiemTichLuyKH (@MaKH VARCHAR(20))
RETURNS INT
AS
BEGIN
    DECLARE @Diem INT = 0;
    SELECT @Diem = DiemTichLuy FROM KHACHHANG WHERE MaKH = @MaKH;
    RETURN ISNULL(@Diem, 0);
END;
GO

-- 4. fn_TinhDoanhThuTheoGiaiDoan
-- Tính doanh thu hóa đơn bán được trong khoảng thời gian chỉ định
CREATE FUNCTION fn_TinhDoanhThuTheoGiaiDoan (@NgayBatDau DATETIME, @NgayKetThuc DATETIME)
RETURNS DECIMAL(18, 2)
AS
BEGIN
    DECLARE @DoanhThu DECIMAL(18, 2) = 0;
    SELECT @DoanhThu = SUM(TongTien)
    FROM HOADON
    WHERE NgayLap BETWEEN @NgayBatDau AND @NgayKetThuc 
      AND TrangThaiThanhToan = N'Đã thanh toán' 
      AND TrangThai = N'Hoạt động';
    RETURN ISNULL(@DoanhThu, 0);
END;
GO

-- 5. fn_LayDanhSachKinhSapHetHang
-- Hàm dạng bảng (Inline Table-Valued Function): Lấy danh sách sản phẩm kính sắp hết hàng (tồn dưới ngưỡng quy định)
CREATE FUNCTION fn_LayDanhSachKinhSapHetHang (@Nguong INT)
RETURNS TABLE
AS
RETURN (
    SELECT K.MaKinh, K.MaModel, K.TonKho, T.TenThuongHieu, L.TenLoaiKinh, K.GiaCa
    FROM KINH K
    LEFT JOIN THUONGHIEU T ON K.MaThuongHieu = T.MaThuongHieu
    LEFT JOIN LOAIKINH L ON K.MaLoaiKinh = L.MaLoaiKinh
    WHERE K.TonKho <= @Nguong AND K.TrangThai = N'Kinh doanh'
);
GO


-- ------------------------------------------
-- B. 5 STORED PROCEDURES (VỚI TRANSACTION)
-- ------------------------------------------

-- 1. sp_ThemKinh
-- Thủ tục thêm một kính mới có kiểm tra tính hợp lệ
CREATE PROCEDURE sp_ThemKinh
    @MaKinh VARCHAR(20),
    @MaModel VARCHAR(50),
    @KieuDang NVARCHAR(100),
    @MauSac NVARCHAR(50),
    @ChatLieuKhung NVARCHAR(100),
    @KichThuoc NVARCHAR(50),
    @GiaCa DECIMAL(18, 2),
    @TonKho INT,
    @MaThuongHieu VARCHAR(20),
    @MaLoaiKinh VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Kiểm tra mã kính trùng lặp
    IF EXISTS (SELECT 1 FROM KINH WHERE MaKinh = @MaKinh)
    BEGIN
        RAISERROR(N'Mã kính này đã tồn tại trong hệ thống.', 16, 1);
        RETURN;
    END

    -- Kiểm tra mã model trùng lặp
    IF EXISTS (SELECT 1 FROM KINH WHERE MaModel = @MaModel)
    BEGIN
        RAISERROR(N'Mã Model này đã được đăng ký cho kính khác.', 16, 1);
        RETURN;
    END

    -- Kiểm tra xem thương hiệu và loại kính có tồn tại
    IF NOT EXISTS (SELECT 1 FROM THUONGHIEU WHERE MaThuongHieu = @MaThuongHieu)
    BEGIN
        RAISERROR(N'Thương hiệu chỉ định không tồn tại.', 16, 1);
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM LOAIKINH WHERE MaLoaiKinh = @MaLoaiKinh)
    BEGIN
        RAISERROR(N'Loại kính chỉ định không tồn tại.', 16, 1);
        RETURN;
    END

    -- Thực hiện thêm mới
    INSERT INTO KINH (MaKinh, MaModel, KieuDang, MauSac, ChatLieuKhung, KichThuoc, GiaCa, TonKho, MaThuongHieu, MaLoaiKinh, TrangThai)
    VALUES (@MaKinh, @MaModel, @KieuDang, @MauSac, @ChatLieuKhung, @KichThuoc, @GiaCa, @TonKho, @MaThuongHieu, @MaLoaiKinh, N'Kinh doanh');
END;
GO

-- 2. sp_TaoPhieuNhap
-- Tạo phiếu nhập hàng và thêm chi tiết nhập hàng bằng TRANSACTION
CREATE PROCEDURE sp_TaoPhieuNhap
    @MaPN VARCHAR(20),
    @MaNV VARCHAR(20),
    @MaNCC VARCHAR(20),
    @NgayNhap DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Kiểm tra mã phiếu nhập đã tồn tại
    IF EXISTS (SELECT 1 FROM PHIEUNHAP WHERE MaPN = @MaPN)
    BEGIN
        RAISERROR(N'Mã phiếu nhập này đã tồn tại.', 16, 1);
        RETURN;
    END

    BEGIN TRANSACTION;
    BEGIN TRY
        INSERT INTO PHIEUNHAP (MaPN, NgayNhap, MaNV, MaNCC, TongTien, TrangThai)
        VALUES (@MaPN, @NgayNhap, @MaNV, @MaNCC, 0, N'Hoàn thành');
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH
END;
GO

-- 3. sp_TaoHoaDon
-- Tạo một hóa đơn bán hàng cơ sở chưa có chi tiết, tự động chọn mã khuyến mại mặc định là không giảm giá nếu rỗng
CREATE PROCEDURE sp_TaoHoaDon
    @MaHoaDon VARCHAR(20),
    @MaKH VARCHAR(20),
    @MaNV VARCHAR(20),
    @MaKM VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF EXISTS (SELECT 1 FROM HOADON WHERE MaHoaDon = @MaHoaDon)
    BEGIN
        RAISERROR(N'Mã hóa đơn này đã tồn tại.', 16, 1);
        RETURN;
    END
    
    IF @MaKM IS NULL OR @MaKM = ''
    BEGIN
        SET @MaKM = 'KM_NONE';
    END

    INSERT INTO HOADON (MaHoaDon, MaKH, MaNV, MaKM, NgayLap, TongTien, TrangThaiThanhToan, GhiChu, TrangThai)
    VALUES (@MaHoaDon, @MaKH, @MaNV, @MaKM, GETDATE(), 0, N'Chưa thanh toán', NULL, N'Hoạt động');
END;
GO

-- 4. sp_ThanhToanHoaDon
-- Ghi nhận thanh toán cho một hóa đơn sử dụng Transaction
CREATE PROCEDURE sp_ThanhToanHoaDon
    @MaTT VARCHAR(20),
    @MaHoaDon VARCHAR(20),
    @HinhThucTT NVARCHAR(50),
    @SoTien DECIMAL(18, 2) = NULL -- Sử dụng kiểu số tiêu chuẩn
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @ActualSoTien DECIMAL(18, 2);
    SELECT @ActualSoTien = TongTien FROM HOADON WHERE MaHoaDon = @MaHoaDon;
    
    IF @ActualSoTien IS NULL
    BEGIN
        RAISERROR(N'Không tìm thấy hóa đơn cần thanh toán.', 16, 1);
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM THANHTOAN WHERE MaTT = @MaTT)
    BEGIN
        RAISERROR(N'Mã giao dịch thanh toán đã tồn tại.', 16, 1);
        RETURN;
    END

    BEGIN TRANSACTION;
    BEGIN TRY
        -- Thêm bản ghi thanh toán
        INSERT INTO THANHTOAN (MaTT, MaHoaDon, NgayTT, HinhThucTT, SoTien, TrangThai)
        VALUES (@MaTT, @MaHoaDon, GETDATE(), @HinhThucTT, @ActualSoTien, N'Thành công');
        
        -- Cập nhật trạng thái hóa đơn
        UPDATE HOADON
        SET TrangThaiThanhToan = N'Đã thanh toán'
        WHERE MaHoaDon = @MaHoaDon;
        
        -- Tự động tạo phiếu bảo hành cho từng sản phẩm trong hóa đơn (mỗi sản phẩm bảo hành 1 năm)
        DECLARE @MaKinh VARCHAR(20);
        DECLARE @Counter INT = 1;
        
        DECLARE cur_BaoHanh CURSOR FOR 
        SELECT MaKinh FROM CHITIETHOADON WHERE MaHoaDon = @MaHoaDon;
        
        OPEN cur_BaoHanh;
        FETCH NEXT FROM cur_BaoHanh INTO @MaKinh;
        
        WHILE @@FETCH_STATUS = 0
        BEGIN
            --DECLARE @MaBH VARCHAR(20) = 'BH' + SUBSTRING(@MaHoaDon, 3, 10) + '_' + CAST(@Counter AS VARCHAR(5));
            DECLARE @MaBH VARCHAR(50) =
'BH_' + REPLACE(CONVERT(VARCHAR(36), NEWID()), '-', '');
            
            INSERT INTO BAOHANH (MaBaoHanh, MaHoaDon, MaKinh, NgayBatDau, NgayKetThuc, TrangThaiBH, TrangThai)
            VALUES (@MaBH, @MaHoaDon, @MaKinh, CAST(GETDATE() AS DATE), DATEADD(year, 1, CAST(GETDATE() AS DATE)), N'Còn hạn', N'Hoạt động');
            
            SET @Counter = @Counter + 1;
            FETCH NEXT FROM cur_BaoHanh INTO @MaKinh;
        END
        
        CLOSE cur_BaoHanh;
        DEALLOCATE cur_BaoHanh;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH
END;
GO

-- 5. sp_CapNhatNhanVien
-- Quản lý/Cập nhật nhân viên và tính lương cơ bản
CREATE PROCEDURE sp_CapNhatNhanVien
    @MaNV VARCHAR(20),
    @TenNV NVARCHAR(100),
    @SoDienThoai VARCHAR(15),
    @ChucVu NVARCHAR(50),
    @Luong DECIMAL(18, 2),
    @TrangThai NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    
    IF NOT EXISTS (SELECT 1 FROM NHANVIEN WHERE MaNV = @MaNV)
    BEGIN
        RAISERROR(N'Nhân viên này không tồn tại trên hệ thống.', 16, 1);
        RETURN;
    END

    UPDATE NHANVIEN
    SET TenNV = @TenNV,
        SoDienThoai = @SoDienThoai,
        ChucVu = @ChucVu,
        Luong = @Luong,
        TrangThai = @TrangThai
    WHERE MaNV = @MaNV;
END;
GO


-- ------------------------------------------
-- C. 5 TRIGGERS
-- ------------------------------------------

-- 1. trg_CapNhatTonKhoKhiNhapHang
-- Tự động tăng số lượng tồn kho của mắt kính khi nhập hàng thành công
CREATE TRIGGER trg_CapNhatTonKhoKhiNhapHang
ON CTPHIEUNHAP
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE KINH
    SET TonKho = KINH.TonKho + i.SoLuong
    FROM KINH
    INNER JOIN inserted i ON KINH.MaKinh = i.MaKinh
    WHERE i.TrangThai = N'Hoạt động';
END;
GO

-- 2. trg_CapNhatTonKhoKhiBanHang
-- Tự động giảm số lượng tồn kho của mắt kính khi lập chi tiết hóa đơn
CREATE TRIGGER trg_CapNhatTonKhoKhiBanHang
ON CHITIETHOADON
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE KINH
    SET TonKho = KINH.TonKho - i.SoLuong
    FROM KINH
    INNER JOIN inserted i ON KINH.MaKinh = i.MaKinh
    WHERE i.TrangThai = N'Hoạt động';
END;
GO

-- 3. trg_KiemTraTonKhoTruocKhiBan
-- Kiểm tra số lượng tồn kho trước khi đồng ý chèn vào hóa đơn bán, chặn giao dịch nếu không đủ hàng
CREATE TRIGGER trg_KiemTraTonKhoTruocKhiBan
ON CHITIETHOADON
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Kiểm tra nếu tồn kho nhỏ hơn số lượng muốn bán
    IF EXISTS (
        SELECT 1
        FROM inserted i
        INNER JOIN KINH k ON i.MaKinh = k.MaKinh
        WHERE k.TonKho < i.SoLuong
    )
    BEGIN
        RAISERROR(N'Giao dịch thất bại: Số lượng sản phẩm tồn kho không đủ để bán.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    -- Nếu hợp lệ thì thực thi thêm mới
    INSERT INTO CHITIETHOADON (MaHoaDon, MaKinh, SoLuong, DonGia, ThanhTien, TrangThai)
    SELECT MaHoaDon, MaKinh, SoLuong, DonGia, (SoLuong * DonGia), N'Hoạt động'
    FROM inserted;
END;
GO

-- 4. trg_TichDiemKhachHang
-- Tự động tích lũy điểm cho khách hàng khi hóa đơn được cập nhật sang trạng thái "Đã thanh toán"
-- Quy đổi: Mỗi 100,000 VND doanh thu thực tế được 1 điểm tích lũy
CREATE TRIGGER trg_TichDiemKhachHang
ON HOADON
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Chỉ chạy khi hóa đơn chuyển từ "Chưa thanh toán" thành "Đã thanh toán"
    IF EXISTS (
        SELECT 1 
        FROM inserted i
        INNER JOIN deleted d ON i.MaHoaDon = d.MaHoaDon
        WHERE i.TrangThaiThanhToan = N'Đã thanh toán' AND d.TrangThaiThanhToan = N'Chưa thanh toán'
    )
    BEGIN
        UPDATE KHACHHANG
        SET DiemTichLuy = DiemTichLuy + CAST((i.TongTien / 100000) AS INT)
        FROM KHACHHANG
        INNER JOIN inserted i ON KHACHHANG.MaKH = i.MaKH
        INNER JOIN deleted d ON i.MaHoaDon = d.MaHoaDon
        WHERE i.TrangThaiThanhToan = N'Đã thanh toán' AND d.TrangThaiThanhToan = N'Chưa thanh toán';
    END
END;
GO

-- 5. trg_TuDongCapNhatTongTienPhieuNhap
-- Tự động tính toán lại tổng số tiền của phiếu nhập khi có dòng sản phẩm chi tiết được thêm vào
CREATE TRIGGER trg_TuDongCapNhatTongTienPhieuNhap
ON CTPHIEUNHAP
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Cập nhật tổng tiền cho các phiếu nhập liên quan đến sự thay đổi
    UPDATE PHIEUNHAP
    SET TongTien = ISNULL((
        SELECT SUM(SoLuong * DonGiaNhap)
        FROM CTPHIEUNHAP
        WHERE CTPHIEUNHAP.MaPN = PHIEUNHAP.MaPN AND CTPHIEUNHAP.TrangThai = N'Hoạt động'
    ), 0)
    WHERE MaPN IN (
        SELECT DISTINCT MaPN FROM inserted
        UNION
        SELECT DISTINCT MaPN FROM deleted
    );
END;
GO

-- Bổ sung Trigger tự động tính lại tổng hóa đơn HOADON khi có dòng chi tiết CHITIETHOADON được thêm/bớt/sửa
CREATE TRIGGER trg_TuDongCapNhatTongTienHoaDon
ON CHITIETHOADON
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Cập nhật cho các hóa đơn tương ứng bằng cách gọi hàm fn_TinhTongTienHoaDon
    DECLARE @MaHD VARCHAR(20);
    
    DECLARE cur_HD CURSOR FOR
    SELECT DISTINCT MaHoaDon FROM inserted
    UNION
    SELECT DISTINCT MaHoaDon FROM deleted;
    
    OPEN cur_HD;
    FETCH NEXT FROM cur_HD INTO @MaHD;
    
    WHILE @@FETCH_STATUS = 0
    BEGIN
        UPDATE HOADON
        SET TongTien = dbo.fn_TinhTongTienHoaDon(@MaHD)
        WHERE MaHoaDon = @MaHD;
        
        FETCH NEXT FROM cur_HD INTO @MaHD;
    END
    
    CLOSE cur_HD;
    DEALLOCATE cur_HD;
END;
GO


-- ------------------------------------------
-- D. 3 VIEWS NÂNG CAO
-- ------------------------------------------

-- 1. vw_ThongTinKinhDayDu
-- Xem chi tiết tất cả các kính cùng tên loại kính và thương hiệu xuất xứ
CREATE VIEW vw_ThongTinKinhDayDu
AS
SELECT 
    K.MaKinh,
    K.MaModel,
    L.TenLoaiKinh,
    T.TenThuongHieu,
    T.XuatXu,
    K.KieuDang,
    K.MauSac,
    K.ChatLieuKhung,
    K.KichThuoc,
    K.GiaCa,
    K.TonKho,
    K.TrangThai
FROM KINH K
LEFT JOIN LOAIKINH L ON K.MaLoaiKinh = L.MaLoaiKinh
LEFT JOIN THUONGHIEU T ON K.MaThuongHieu = T.MaThuongHieu;
GO

-- 2. vw_BaoCaoDoanhThuHoaDon
-- Tổng hợp thông tin bán hàng phục vụ lập hóa đơn và báo cáo doanh thu
CREATE VIEW vw_BaoCaoDoanhThuHoaDon
AS
SELECT 
    H.MaHoaDon,
    H.NgayLap,
    KH.TenKH,
    KH.SoDienThoai AS SDT_KhachHang,
    NV.TenNV AS NhanVienLap,
    KM.TenKM AS KhuyenMaiApDung,
    KM.PhanTramGiam,
    H.TongTien,
    H.TrangThaiThanhToan,
    H.GhiChu
FROM HOADON H
LEFT JOIN KHACHHANG KH ON H.MaKH = KH.MaKH
LEFT JOIN NHANVIEN NV ON H.MaNV = NV.MaNV
LEFT JOIN KHUYENMAI KM ON H.MaKM = KM.MaKM
WHERE H.TrangThai = N'Hoạt động';
GO

-- 3. vw_LichSuBaoHanh
-- Xem thông tin chi tiết lịch sử và thời hạn bảo hành của khách hàng
CREATE VIEW vw_LichSuBaoHanh
AS
SELECT 
    BH.MaBaoHanh,
    BH.MaHoaDon,
    KH.TenKH,
    KH.SoDienThoai AS SDT_KhachHang,
    K.MaModel,
    K.KieuDang,
    BH.NgayBatDau,
    BH.NgayKetThuc,
    dbo.fn_KiemTraThoiHanBaoHanh(BH.MaBaoHanh) AS TrangThaiBaoHanh
FROM BAOHANH BH
INNER JOIN HOADON H ON BH.MaHoaDon = H.MaHoaDon
INNER JOIN KHACHHANG KH ON H.MaKH = KH.MaKH
INNER JOIN KINH K ON BH.MaKinh = K.MaKinh
WHERE BH.TrangThai = N'Hoạt động';
GO


-- ------------------------------------------
-- E. TRUY VẤN PHÂN TÍCH (JOIN, GROUP BY, HAVING)
-- ------------------------------------------

-- Truy vấn lấy thống kê doanh thu mắt kính theo từng loại kính có tổng doanh số thực tế bán được lớn hơn 3,000,000 VND
-- Sử dụng JOIN nhiều bảng, GROUP BY và điều kiện lọc HAVING
SELECT 
    LK.TenLoaiKinh,
    COUNT(CTHD.MaKinh) AS SoLuotGiaoDich,
    SUM(CTHD.SoLuong) AS TongSoLuongBan,
    SUM(CTHD.ThanhTien) AS DoanhThuChuaGiamGia,
    AVG(CTHD.DonGia) AS GiaBanTrungBinh
FROM CHITIETHOADON CTHD
INNER JOIN KINH K ON CTHD.MaKinh = K.MaKinh
INNER JOIN LOAIKINH LK ON K.MaLoaiKinh = LK.MaLoaiKinh
INNER JOIN HOADON H ON CTHD.MaHoaDon = H.MaHoaDon
WHERE H.TrangThaiThanhToan = N'Đã thanh toán' AND CTHD.TrangThai = N'Hoạt động'
GROUP BY LK.TenLoaiKinh
HAVING SUM(CTHD.ThanhTien) > 3000000
ORDER BY TongSoLuongBan DESC;
GO


-- ------------------------------------------
-- F. CURSOR NÂNG CAO
-- ------------------------------------------

-- Thủ tục sử dụng CURSOR để duyệt tăng lương cho toàn bộ nhân viên bán hàng (ChucVu = N'Nhân viên bán hàng')
-- có thâm niên làm việc trên 1 năm (365 ngày kể từ ngày vào làm) thêm 10% lương cơ bản
CREATE PROCEDURE sp_TangLuongNhanVienThamNien
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @MaNV VARCHAR(20);
    DECLARE @TenNV NVARCHAR(100);
    DECLARE @LuongCu DECIMAL(18, 2);
    DECLARE @NgayVaoLam DATE;
    
    -- Khai báo cursor duyệt qua danh sách nhân viên thỏa mãn điều kiện thâm niên
    DECLARE cur_NV CURSOR FOR
    SELECT MaNV, TenNV, Luong, NgayVaoLam
    FROM NHANVIEN
    WHERE ChucVu = N'Nhân viên bán hàng' 
      AND DATEDIFF(day, NgayVaoLam, GETDATE()) >= 365
      AND TrangThai = N'Đang làm việc';
      
    OPEN cur_NV;
    FETCH NEXT FROM cur_NV INTO @MaNV, @TenNV, @LuongCu, @NgayVaoLam;
    
    PRINT '==== DANH SÁCH NHÂN VIÊN ĐƯỢC TĂNG LƯƠNG ====';
    
    WHILE @@FETCH_STATUS = 0
    BEGIN
        DECLARE @LuongMoi DECIMAL(18, 2) = @LuongCu * 1.10;
        
        -- Thực hiện cập nhật lương
        UPDATE NHANVIEN
        SET Luong = @LuongMoi
        WHERE MaNV = @MaNV;
        
        PRINT N'Nhân viên: ' + @TenNV + ' (' + @MaNV + ') - Lương cũ: ' + CAST(@LuongCu AS VARCHAR(20)) + ' -> Lương mới: ' + CAST(@LuongMoi AS VARCHAR(20));
        
        FETCH NEXT FROM cur_NV INTO @MaNV, @TenNV, @LuongCu, @NgayVaoLam;
    END
    
    CLOSE cur_NV;
    DEALLOCATE cur_NV;
END;
GO


-- ==========================================
-- 4. BẢO MẬT HỆ THỐNG (LOGIN, USER, ROLE, PHÂN QUYỀN)
-- ==========================================

-- Tạo Roles hệ thống
IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'StoreAdminRole')
BEGIN
    CREATE ROLE StoreAdminRole;
END

IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'StoreStaffRole')
BEGIN
    CREATE ROLE StoreStaffRole;
END
GO

-- Cấp quyền cho StoreAdminRole (Có quyền quản trị toàn bộ bảng, procedure, function, view)
GRANT CONTROL TO StoreAdminRole;
GO

-- Cấp quyền cho StoreStaffRole (Quyền cơ bản của nhân viên bán hàng)
-- Được xem danh sách sản phẩm, loại kính, thương hiệu, khách hàng, khuyến mãi
GRANT SELECT ON KINH TO StoreStaffRole;
GRANT SELECT ON LOAIKINH TO StoreStaffRole;
GRANT SELECT ON THUONGHIEU TO StoreStaffRole;
GRANT SELECT ON KHUYENMAI TO StoreStaffRole;
GRANT SELECT, INSERT, UPDATE ON KHACHHANG TO StoreStaffRole;

-- Được quản lý hóa đơn, chi tiết hóa đơn, thanh toán, bảo hành
GRANT SELECT, INSERT, UPDATE ON HOADON TO StoreStaffRole;
GRANT SELECT, INSERT ON CHITIETHOADON TO StoreStaffRole;
GRANT SELECT, INSERT ON THANHTOAN TO StoreStaffRole;
GRANT SELECT, INSERT, UPDATE ON BAOHANH TO StoreStaffRole;

-- Quyền thực thi các Procedure thiết yếu
GRANT EXECUTE ON sp_TaoHoaDon TO StoreStaffRole;
GRANT EXECUTE ON sp_ThanhToanHoaDon TO StoreStaffRole;
GRANT EXECUTE ON sp_ThemKinh TO StoreStaffRole;

-- Quyền xem các View báo cáo
GRANT SELECT ON vw_ThongTinKinhDayDu TO StoreStaffRole;
GRANT SELECT ON vw_BaoCaoDoanhThuHoaDon TO StoreStaffRole;
GRANT SELECT ON vw_LichSuBaoHanh TO StoreStaffRole;

-- Từ chối xem thông tin lương nhân viên nhạy cảm
DENY SELECT, UPDATE ON NHANVIEN(Luong) TO StoreStaffRole;
GO


-- ==========================================
-- 5. KỊCH BẢN BACKUP VÀ RESTORE DATABASE
-- ==========================================

/*
-- Kịch bản Backup Full Database (Cần cấp quyền hệ thống khi thực thi)
BACKUP DATABASE GlassesStoreDB
TO DISK = 'C:\Users\Admin\.gemini\antigravity\scratch\GlassesStoreManager\database\GlassesStoreDB.bak'
WITH FORMAT,
     MEDIANAME = 'SQLServerBackups',
     NAME = 'Full Backup of GlassesStoreDB';
GO

-- Kịch bản Restore Full Database
USE master;
GO
ALTER DATABASE GlassesStoreDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO
RESTORE DATABASE GlassesStoreDB
FROM DISK = 'C:\Users\Admin\.gemini\antigravity\scratch\GlassesStoreManager\database\GlassesStoreDB.bak'
WITH REPLACE;
GO
ALTER DATABASE GlassesStoreDB SET MULTI_USER;
GO
*/
