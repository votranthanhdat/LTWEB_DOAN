CREATE DATABASE QL_BANHANG
GO
USE QL_BANHANG
GO

CREATE TABLE TAIKHOAN
(
	MATK INT IDENTITY(1,1) NOT NULL,
	TENDN NVARCHAR(50) UNIQUE NOT NULL,
    Email VARCHAR(100) NULL,
	MATKHAU VARCHAR(100) NOT NULL,
	VAITRO NVARCHAR(30) NOT NULL,
	NGAYTAO DATETIME NOT NULL DEFAULT GETDATE(),
	TRANGTHAI NVARCHAR(50) NOT NULL,
	CONSTRAINT PK_TAIKHOAN PRIMARY KEY(MATK)
)
GO

CREATE TABLE KHACHHANG
(
	MAKH INT IDENTITY(1, 1) NOT NULL,
    MATK INT NULL,
	HOTENKH NVARCHAR(50) NOT NULL,
	NGAYSINH DATE NOT NULL,
	GIOITINH NVARCHAR(10) NOT NULL,
	DIACHI NVARCHAR(80) NOT NULL,
	SDT VARCHAR(11) NOT NULL,
	EMAIL NVARCHAR(50) NOT NULL,
	CONSTRAINT PK_KHACHHANG PRIMARY KEY(MAKH),
    CONSTRAINT FK_KHACHHANG_TAIKHOAN FOREIGN KEY(MATK) REFERENCES TAIKHOAN(MATK) ON DELETE SET NULL
)
GO

CREATE TABLE NHASANXUAT
(
	MANSX INT IDENTITY(1, 1) NOT NULL,
	TENNSX NVARCHAR(50) NOT NULL,
	SDT VARCHAR(11) NOT NULL,
	EMAIL NVARCHAR(50) NOT NULL,
	DIACHI NVARCHAR(80) NOT NULL,
	CONSTRAINT PK_NHASANXUAT PRIMARY KEY(MANSX)
)

CREATE TABLE LOAIHANG
(
	MALOAI INT IDENTITY(1, 1) NOT NULL,
	TENLOAI NVARCHAR(50) NOT NULL,
	CONSTRAINT PK_LOAIHANG PRIMARY KEY(MALOAI)
)

CREATE TABLE HANGHOA
(
	MAHG INT IDENTITY(1, 1) NOT NULL,
	TENHG NVARCHAR(50) NOT NULL,
	DVT NVARCHAR(20) NOT NULL,
	SOLUONGTON INT CHECK(SOLUONGTON >= 0) NOT NULL,
	GIABAN DECIMAL(18,2) NOT NULL DEFAULT 0,
	HINHANH NVARCHAR(200) NOT NULL,
	MALOAI INT NOT NULL,
	MANSX INT NOT NULL,
	CONSTRAINT PK_HANGHOA PRIMARY KEY(MAHG),
	CONSTRAINT FK_HANGHOA_LOAIHANG FOREIGN KEY(MALOAI) REFERENCES LOAIHANG(MALOAI),
	CONSTRAINT FK_HANGHOA_NHASANXUAT FOREIGN KEY(MANSX) REFERENCES NHASANXUAT(MANSX)
)
-- Thêm cột TrangThai (Kiểu BIT: True/False)
ALTER TABLE HANGHOA ADD TrangThai BIT DEFAULT 1;
GO

-- Cập nhật tất cả sản phẩm cũ thành "Đang kinh doanh"
UPDATE HANGHOA SET TrangThai = 1;
CREATE TABLE HINHSANPHAM
(
    MAHINH INT IDENTITY(1,1) PRIMARY KEY,
    MAHG INT NOT NULL,
    DUONGDAN NVARCHAR(200) NOT NULL,
    MOTA NVARCHAR(200) NULL,
    CONSTRAINT FK_HINHANH_HANGHOA FOREIGN KEY(MAHG) REFERENCES HANGHOA(MAHG)
)

CREATE TABLE NHANVIEN
(
	MANV INT IDENTITY(1, 1) NOT NULL,
	HOTEN NVARCHAR(50) NOT NULL,
	NGAYSINH DATE NOT NULL,
	GIOITINH NVARCHAR(10) NOT NULL,
	DIACHI NVARCHAR(80) NOT NULL,
	SDT VARCHAR(11) NOT NULL,
	EMAIL NVARCHAR(50) NOT NULL,
	CHUCVU NVARCHAR(50) NOT NULL,
	CONSTRAINT PK_NHANVIEN PRIMARY KEY(MANV)
)

CREATE TABLE HOADON
(
	MAHD INT IDENTITY(1, 1) NOT NULL,
	NGAYLAP DATE NOT NULL DEFAULT GETDATE(),
	TRANGTHAI NVARCHAR(50) NOT NULL,
	MAKH INT NOT NULL,
	MANV INT NOT NULL,
	CONSTRAINT PK_HOADON PRIMARY KEY(MAHD),
	CONSTRAINT FK_HOADON_KHACHHANG FOREIGN KEY(MAKH) REFERENCES KHACHHANG(MAKH),
	CONSTRAINT FK_HOADON_NHANVIEN FOREIGN KEY(MANV) REFERENCES NHANVIEN(MANV)
)

CREATE TABLE CHITIETHD
(
	MAHD INT NOT NULL,
	MAHG INT NOT NULL,
	SOLUONG INT NOT NULL,
	GIABAN DECIMAL(18,2) NOT NULL,
	CONSTRAINT PK_CHITIETHD PRIMARY KEY(MAHD, MAHG),
	CONSTRAINT FK_CHITIETHD_HOADON FOREIGN KEY(MAHD) REFERENCES HOADON(MAHD),
	CONSTRAINT FK_CHITIETHD_HANGHOA FOREIGN KEY(MAHG) REFERENCES HANGHOA(MAHG),
	CONSTRAINT CHK_CHITIETHD CHECK(SOLUONG >= 0 AND GIABAN >= 0)
)

CREATE TABLE NHACUNGCAP
(
	MANCC INT IDENTITY(1, 1) NOT NULL,
	TENNCC NVARCHAR(50) NOT NULL,
	SDT VARCHAR(11) NOT NULL,
	EMAIL NVARCHAR(50) NOT NULL,
	DIACHI NVARCHAR(80) NOT NULL,
	CONSTRAINT PK_NHACUNGCAP PRIMARY KEY(MANCC)
)

CREATE TABLE PHIEUNHAP
(
	MAPN INT IDENTITY(1, 1) NOT NULL,
	NGAYNHAP DATE NOT NULL DEFAULT GETDATE(),
	MANCC INT NOT NULL,
	CONSTRAINT PK_PHIEUNHAP PRIMARY KEY(MAPN),
	CONSTRAINT FK_PHIEUNHAP_NHACUNGCAP FOREIGN KEY(MANCC) REFERENCES NHACUNGCAP(MANCC)
)

CREATE TABLE CHITIETPN
(
	MAPN INT NOT NULL,
	MAHG INT NOT NULL,
	SOLUONG INT NOT NULL,
	GIANHAP DECIMAL(18,2) NOT NULL,
	CONSTRAINT PK_CHITIETPN PRIMARY KEY(MAPN, MAHG),
	CONSTRAINT FK_CHITIETPN_PHIEUNHAP FOREIGN KEY(MAPN) REFERENCES PHIEUNHAP(MAPN),
	CONSTRAINT FK_CHITIETPN_HANGHOA FOREIGN KEY(MAHG) REFERENCES HANGHOA(MAHG),
	CONSTRAINT CHK_CHITIETPN CHECK(SOLUONG >= 0 AND GIANHAP >= 0)
)

CREATE TABLE DONDATHANG (
    MaDDH INT IDENTITY(1,1) PRIMARY KEY,
    MaKH INT NULL, 
    NgayDat DATETIME DEFAULT GETDATE(),
    TongTien DECIMAL(18, 0) NOT NULL,
    TenNguoiNhan NVARCHAR(100) NOT NULL, 
    DiaChiGiao NVARCHAR(255) NOT NULL,
    SDT_GiaoHang VARCHAR(15) NOT NULL,
    EmailLienHe VARCHAR(100) NULL,
    TrangThaiDonHang NVARCHAR(50) DEFAULT N'Chờ xử lý',
    CONSTRAINT FK_DONDATHANG_KHACHHANG FOREIGN KEY (MaKH) REFERENCES KHACHHANG(MAKH)
)

CREATE TABLE CHITIET_DDH (
    MaDDH INT NOT NULL,
    MAHG INT NOT NULL,
    SoLuong INT NOT NULL,
    DonGia DECIMAL(18, 0) NOT NULL,
    PRIMARY KEY (MaDDH, MAHG),
    CONSTRAINT FK_CHITIET_DONDH_WEB FOREIGN KEY (MaDDH) REFERENCES DONDATHANG(MaDDH) ON DELETE CASCADE,
    CONSTRAINT FK_CHITIET_HANGHOA_WEB FOREIGN KEY (MAHG) REFERENCES HANGHOA(MAHG)
)
ALTER TABLE DONDATHANG ADD HinhThucTT INT DEFAULT 0;
GO
CREATE TABLE DANHGIA (
    MADG INT IDENTITY(1,1) PRIMARY KEY,
    MAHG INT NOT NULL,
    MAKH INT NULL, 
    TENNGUOIDG NVARCHAR(100) NOT NULL,
    NOIDUNG NVARCHAR(1000) NULL,
    SOSAO INT NOT NULL DEFAULT 5,
    NGAYDG DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_DANHGIA_HANGHOA_WEB FOREIGN KEY (MAHG) REFERENCES HANGHOA(MAHG) ON DELETE CASCADE,
    CONSTRAINT FK_DANHGIA_KHACHHANG_WEB FOREIGN KEY (MAKH) REFERENCES KHACHHANG(MAKH)
)
GO
CREATE TABLE BANNER
(
    MaBanner INT IDENTITY(1,1) PRIMARY KEY,
    TenBanner NVARCHAR(100) NOT NULL, 
    HinhAnh VARCHAR(255) NOT NULL,    
    LienKet VARCHAR(255) NULL,        
    ThuTu INT DEFAULT 1,             
    HienThi BIT DEFAULT 1             
)
GO
CREATE TABLE TINNHAN
(
    MaTN INT IDENTITY(1,1) PRIMARY KEY,
    MaKH INT NULL,             -- Nếu khách chưa đăng nhập thì để NULL
    NoiDung NVARCHAR(MAX),     -- Nội dung tin nhắn
    NgayGui DATETIME DEFAULT GETDATE(),
    LaAdmin BIT DEFAULT 0      -- 0: Khách nói, 1: Bot/Admin nói
)
-- Thêm vài dữ liệu mẫu
INSERT INTO BANNER (TenBanner, HinhAnh, ThuTu, HienThi) VALUES 
(N'Banner Chính', 'main-banner.jpg', 1, 1),
(N'Banner Sale Hè', 'side-banner-1.png', 2, 1);
INSERT INTO TAIKHOAN (TENDN, Email, MATKHAU, VAITRO, TRANGTHAI) VALUES
(N'admin', 'admin@shop.com', '123456', N'Quản trị', N'Hoạt động'),
(N'hoalt', 'hoa@shop.com', '123456', N'Nhân viên', N'Hoạt động'),
(N'longpv', 'long@shop.com', '123456', N'Kế toán', N'Hoạt động'),
(N'khach1', 'vana@gmail.com', '123456', N'Khách hàng', N'Hoạt động'),
(N'khach2', 'thib@gmail.com', '123456', N'Khách hàng', N'Hoạt động'),
(N'khach3', 'vanc@gmail.com', '123456', N'Khách hàng', N'Khóa'),
(N'thu_ngan', 'thungan@shop.com', '123456', N'Thu ngân', N'Hoạt động'),
(N'kho1', 'kho@shop.com', '123456', N'Kho', N'Hoạt động'),
(N'khach4', 'thid@gmail.com', '123456', N'Khách hàng', N'Hoạt động'),
(N'khach5', 'vane@gmail.com', '123456', N'Khách hàng', N'Hoạt động');

INSERT INTO KHACHHANG (HOTENKH, NGAYSINH, GIOITINH, DIACHI, SDT, EMAIL, MATK) VALUES
(N'Nguyễn Văn A', '1990-05-12', N'Nam', N'Hà Nội', '0912345678', 'vana@gmail.com', 4),
(N'Trần Thị B', '1992-07-23', N'Nữ', N'Hồ Chí Minh', '0987654321', 'thib@gmail.com', 5),
(N'Lê Văn C', '1988-03-15', N'Nam', N'Đà Nẵng', '0977123456', 'vanc@gmail.com', 6),
(N'Phạm Thị D', '1995-10-10', N'Nữ', N'Hải Phòng', '0911456789', 'thid@gmail.com', 9),
(N'Hoàng Văn E', '1991-01-20', N'Nam', N'Cần Thơ', '0933456789', 'vane@gmail.com', 10),
(N'Đỗ Thị F', '1993-06-14', N'Nữ', N'Hà Nam', '0923456781', 'thif@gmail.com', NULL),
(N'Ngô Văn G', '1989-09-19', N'Nam', N'Bắc Ninh', '0909123456', 'vang@gmail.com', NULL),
(N'Bùi Thị H', '1996-12-05', N'Nữ', N'Nghệ An', '0989123123', 'thih@gmail.com', NULL),
(N'Phan Văn I', '1994-04-04', N'Nam', N'Thái Bình', '0978234567', 'vani@gmail.com', NULL),
(N'Vũ Thị K', '1997-11-09', N'Nữ', N'Hà Nội', '0919876543', 'thik@gmail.com', NULL);

INSERT INTO NHASANXUAT (TENNSX, SDT, EMAIL, DIACHI) VALUES
(N'Samsung', '0901112233', 'contact@samsung.com', N'Hàn Quốc'),
(N'Apple', '0902223344', 'contact@apple.com', N'Mỹ'),
(N'Sony', '0903334455', 'contact@sony.jp', N'Nhật Bản'),
(N'LG', '0904445566', 'contact@lg.kr', N'Hàn Quốc'),
(N'Dell', '0905556677', 'support@dell.com', N'Mỹ'),
(N'HP', '0906667788', 'support@hp.com', N'Mỹ'),
(N'Asus', '0907778899', 'info@asus.com', N'Đài Loan'),
(N'Acer', '0908889900', 'info@acer.com', N'Đài Loan'),
(N'Xiaomi', '0909991001', 'contact@xiaomi.com', N'Trung Quốc'),
(N'Oppo', '0910002002', 'contact@oppo.com', N'Trung Quốc');

INSERT INTO LOAIHANG (TENLOAI) VALUES
(N'Mainboard'),(N'CPU'),(N'RAM'),(N'Ổ cứng SSD'),(N'Card đồ họa'),
(N'Nguồn máy tính'),(N'Vỏ case'),(N'Màn hình'),(N'Tản nhiệt'),(N'Bàn phím cơ');

INSERT INTO HANGHOA (TENHG, DVT, SOLUONGTON, GIABAN, HINHANH, MALOAI, MANSX) VALUES
(N'Mainboard ASUS PRIME B760M-A', N'Cái', 25, 3290000, N'asus_b760m_a.jpg', 1, 7),
(N'CPU Intel Core i7-13700K', N'Cái', 15, 9890000, N'intel_i7_13700k.jpg', 2, 5),
(N'RAM Kingston Fury Beast 16GB DDR5 5600MHz', N'Cái', 40, 1590000, N'kingston_fury_ddr5.jpg', 3, 6),
(N'SSD Samsung 980 PRO 1TB NVMe', N'Cái', 35, 2990000, N'samsung_980pro.jpg', 4, 1),
(N'Card đồ họa ASUS RTX 4070 12GB', N'Cái', 10, 15990000, N'asus_rtx4070.jpg', 5, 7),
(N'Nguồn Corsair RM750e 750W 80+ Gold', N'Cái', 20, 2590000, N'corsair_rm750e.jpg', 6, 8),
(N'Vỏ Case Cooler Master TD500 Mesh', N'Cái', 18, 1890000, N'cooler_master_td500.jpg', 7, 9),
(N'Màn hình LG UltraGear 27” 165Hz', N'Cái', 12, 5490000, N'lg_ultragear_27.jpg', 8, 4),
(N'Tản nhiệt DeepCool AK400', N'Cái', 25, 890000, N'deepcool_ak400.jpg', 9, 10),
(N'Bàn phím cơ Keychron K8 Pro RGB', N'Cái', 30, 2390000, N'keychron_k8pro.jpg', 10, 3);

INSERT INTO HINHSANPHAM (MAHG, DUONGDAN, MOTA) VALUES
(1, N'images/mainboard_asus_b760m_a_front.jpg', N'Hình chụp mặt trước mainboard ASUS PRIME B760M-A'),
(1, N'images/mainboard_asus_b760m_a_back.jpg', N'Mặt sau bo mạch chủ ASUS PRIME B760M-A'),
(2, N'images/intel_i7_13700k_box.jpg', N'Hộp CPU Intel Core i7-13700K chính hãng'),
(2, N'images/intel_i7_13700k_chip.jpg', N'Hình ảnh chip Intel Core i7-13700K'),
(3, N'images/kingston_fury_ddr5_16gb.jpg', N'RAM Kingston Fury Beast DDR5 16GB 5600MHz'),
(3, N'images/kingston_fury_ddr5_dual.jpg', N'Bộ đôi RAM Kingston Fury Beast lắp trong máy'),
(4, N'images/samsung_980pro_1tb.jpg', N'SSD Samsung 980 PRO 1TB chuẩn NVMe PCIe 4.0'),
(4, N'images/samsung_980pro_box.jpg', N'Hộp sản phẩm SSD Samsung 980 PRO 1TB'),
(5, N'images/asus_rtx4070_dual.jpg', N'Card đồ họa ASUS RTX 4070 12GB GDDR6X'),
(5, N'images/asus_rtx4070_backplate.jpg', N'Mặt sau và tản nhiệt của ASUS RTX 4070'),
(6, N'images/corsair_rm750e.jpg', N'Nguồn máy tính Corsair RM750e 80+ Gold'),
(6, N'images/corsair_rm750e_cable.jpg', N'Dây nguồn modular của Corsair RM750e'),
(7, N'images/cooler_master_td500_mesh_front.jpg', N'Mặt trước case Cooler Master TD500 Mesh RGB'),
(7, N'images/cooler_master_td500_mesh_side.jpg', N'Mặt bên hông trong suốt của case'),
(8, N'images/lg_ultragear_27_front.jpg', N'Màn hình LG UltraGear 27 inch 165Hz QHD'),
(8, N'images/lg_ultragear_27_back.jpg', N'Mặt sau màn hình LG UltraGear 27”'),
(9, N'images/deepcool_ak400.jpg', N'Tản nhiệt DeepCool AK400 hiệu suất cao'),
(9, N'images/deepcool_ak400_install.jpg', N'Tản nhiệt DeepCool AK400 khi lắp trong PC'),
(10, N'images/keychron_k8pro_rgb.jpg', N'Bàn phím cơ không dây Keychron K8 Pro RGB'),
(10, N'images/keychron_k8pro_keycaps.jpg', N'Chi tiết phím và đèn RGB của Keychron K8 Pro');

INSERT INTO NHANVIEN (HOTEN, NGAYSINH, GIOITINH, DIACHI, SDT, EMAIL, CHUCVU) VALUES
(N'Nguyễn Văn Nam', '1985-03-10', N'Nam', N'Hà Nội', '0911222333', 'namnv@shop.com', N'Quản lý'),
(N'Lê Thị Hoa', '1990-07-22', N'Nữ', N'Hồ Chí Minh', '0922333444', 'hoalt@shop.com', N'Nhân viên bán hàng'),
(N'Phạm Văn Long', '1992-05-18', N'Nam', N'Đà Nẵng', '0933444555', 'longpv@shop.com', N'Kế toán'),
(N'Vũ Thị Trang', '1995-08-08', N'Nữ', N'Hải Phòng', '0944555666', 'trangvt@shop.com', N'Thu ngân'),
(N'Hoàng Minh Tuấn', '1988-11-11', N'Nam', N'Hà Nội', '0955666777', 'tuanhm@shop.com', N'Kho'),
(N'Bùi Thị Hạnh', '1993-04-04', N'Nữ', N'Hà Nam', '0966777888', 'hanhb@shop.com', N'Nhân viên bán hàng'),
(N'Ngô Văn Hùng', '1989-12-25', N'Nam', N'Bắc Giang', '0977888999', 'hungnv@shop.com', N'Kỹ thuật viên'),
(N'Đỗ Thị Lan', '1991-10-01', N'Nữ', N'Cần Thơ', '0988999000', 'landt@shop.com', N'Kế toán'),
(N'Trần Văn Kiên', '1987-09-30', N'Nam', N'Hà Nội', '0999000111', 'kientv@shop.com', N'Quản lý'),
(N'Phan Thị Mai', '1994-02-15', N'Nữ', N'Huế', '0910000222', 'maipt@shop.com', N'Nhân viên bán hàng');

INSERT INTO NHACUNGCAP (TENNCC, SDT, EMAIL, DIACHI) VALUES
(N'Công ty Thiết bị ABC', '0901111222', 'abc@sup.com', N'Hà Nội'),
(N'Công ty Linh kiện Việt', '0902222333', 'viet@sup.com', N'Hồ Chí Minh'),
(N'Công ty Điện tử Đại Nam', '0903333444', 'dainam@sup.com', N'Đà Nẵng'),
(N'Công ty Phụ kiện Hà Thành', '0904444555', 'hathanh@sup.com', N'Hà Nội'),
(N'Công ty Công nghệ Phương Nam', '0905555666', 'phuongnam@sup.com', N'Cần Thơ'),
(N'Công ty Toàn Cầu', '0906666777', 'toancau@sup.com', N'Hà Nội'),
(N'Công ty Kim Long', '0907777888', 'kimlong@sup.com', N'Huế'),
(N'Công ty Đại Phát', '0908888999', 'daiphat@sup.com', N'Hà Nội'),
(N'Công ty Minh Quang', '0909999000', 'minhquang@sup.com', N'Bắc Ninh'),
(N'Công ty Ánh Dương', '0911111222', 'anhduong@sup.com', N'Hà Nam');

INSERT INTO PHIEUNHAP (NGAYNHAP, MANCC) VALUES
('2024-01-05', 1),
('2024-02-10', 2),
('2024-03-12', 3),
('2024-03-15', 4),
('2024-04-01', 5),
('2024-04-25', 6),
('2024-05-10', 7),
('2024-05-20', 8),
('2024-06-02', 9),
('2024-06-18', 10);

INSERT INTO CHITIETPN (MAPN, MAHG, SOLUONG, GIANHAP) VALUES
(1, 1, 10, 25000000),
(2, 2, 15, 22000000),
(3, 3, 5, 16000000),
(4, 4, 8, 18000000),
(5, 5, 20, 4500000),
(6, 6, 4, 15000000),
(7, 7, 6, 6000000),
(8, 8, 7, 19000000),
(9, 9, 50, 600000),
(10, 10, 10, 6000000);

INSERT INTO HOADON (NGAYLAP, TRANGTHAI, MAKH, MANV) VALUES
('2024-07-01', N'Hoàn thành', 1, 2),
('2024-07-03', N'Đang xử lý', 2, 4),
('2024-07-05', N'Hoàn thành', 3, 6),
('2024-07-10', N'Hủy', 4, 2),
('2024-07-15', N'Hoàn thành', 5, 3),
('2024-07-20', N'Đang giao', 6, 1),
('2024-07-25', N'Hoàn thành', 7, 5),
('2024-07-28', N'Hoàn thành', 8, 9),
('2024-08-02', N'Đang xử lý', 9, 8),
('2024-08-05', N'Hoàn thành', 10, 10);

INSERT INTO CHITIETHD (MAHD, MAHG, SOLUONG, GIABAN) VALUES
(1, 1, 1, 29990000),
(2, 2, 1, 25990000),
(3, 3, 1, 18990000),
(4, 5, 2, 5990000),
(5, 6, 1, 17990000),
(6, 9, 3, 890000),
(7, 7, 1, 7990000),
(8, 8, 1, 22990000),
(9, 10, 1, 7990000),
(10, 4, 1, 20990000);

INSERT INTO DANHGIA (MAHG, MAKH, TENNGUOIDG, NOIDUNG, SOSAO) VALUES
(1, 1, N'Nguyễn Văn A', N'Sản phẩm tốt, đóng gói kỹ', 5),
(2, 2, N'Trần Thị B', N'Giao hàng hơi chậm', 4);

PRINT N'Đã khởi tạo lại CSDL QL_BANHANG thành công!';