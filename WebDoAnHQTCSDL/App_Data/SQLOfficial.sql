CREATE DATABASE [QuanLyBanDienTuDoAn]
GO
USE [QuanLyBanDienTuDoAn]
GO

/* =============================================
   PHẦN 1: TẠO CÁC BẢNG (TABLES)
   ============================================= */

/****** 1. Bảng Chức Vụ (Role - Admin/Nhân viên) ******/
CREATE TABLE [dbo].[ChucVu](
	[MaChucVu] [int] IDENTITY(1,1) NOT NULL,
	[TenChucVu] [nvarchar](50) NULL, 
	[MoTa] [nvarchar](200) NULL,
 CONSTRAINT [PK_ChucVu] PRIMARY KEY CLUSTERED ([MaChucVu] ASC)
) ON [PRIMARY]
GO

/****** 2. Bảng Nhân Viên (Backend) ******/
CREATE TABLE [dbo].[NhanVien](
	[MaNV] [int] IDENTITY(1,1) NOT NULL,
	[HoTen] [nvarchar](100) NULL,
	[NgaySinh] [datetime] NULL,
	[DienThoai] [varchar](20) NULL,
	[Email] [varchar](100) NULL,
	[TaiKhoan] [varchar](50) NOT NULL UNIQUE,
	[MatKhau] [nvarchar](100) NOT NULL,
	[MaChucVu] [int] NULL,
	[TrangThai] [bit] DEFAULT 1, -- 1: Đang làm, 0: Nghỉ
 CONSTRAINT [PK_NhanVien] PRIMARY KEY CLUSTERED ([MaNV] ASC)
) ON [PRIMARY]
GO

/****** 3. Bảng Chức Năng (Menu quản trị) ******/
CREATE TABLE [dbo].[ChucNang](
	[MaChucNang] [varchar](50) NOT NULL,
	[TenChucNang] [nvarchar](100) NULL,
	[TenManHinh] [nvarchar](100) NULL,
 CONSTRAINT [PK_ChucNang] PRIMARY KEY CLUSTERED ([MaChucNang] ASC)
) ON [PRIMARY]
GO

/****** 4. Bảng Phân Quyền ******/
CREATE TABLE [dbo].[PhanQuyen](
	[MaChucVu] [int] NOT NULL,
	[MaChucNang] [varchar](50) NOT NULL,
	[Xem] [bit] DEFAULT 0,
	[Them] [bit] DEFAULT 0,
	[Sua] [bit] DEFAULT 0,
	[Xoa] [bit] DEFAULT 0,
 CONSTRAINT [PK_PhanQuyen] PRIMARY KEY CLUSTERED ([MaChucVu] ASC, [MaChucNang] ASC)
) ON [PRIMARY]
GO

/****** 5. Bảng Danh Mục ******/
CREATE TABLE [dbo].[DanhMuc](
	[MaDanhMuc] [int] IDENTITY(1,1) NOT NULL,
	[TenDanhMuc] [nvarchar](100) NULL,
	[MoTa] [nvarchar](500) NULL,
 CONSTRAINT [PK_DanhMuc] PRIMARY KEY CLUSTERED ([MaDanhMuc] ASC)
) ON [PRIMARY]
GO

/****** 6. Bảng Thương Hiệu ******/
CREATE TABLE [dbo].[ThuongHieu](
	[MaThuongHieu] [int] IDENTITY(1,1) NOT NULL,
	[TenThuongHieu] [nvarchar](100) NULL,
	[QuocGia] [nvarchar](50) NULL,
	[Website] [varchar](200) NULL,
	[DienThoai] [varchar](20) NULL,
 CONSTRAINT [PK_ThuongHieu] PRIMARY KEY CLUSTERED ([MaThuongHieu] ASC)
) ON [PRIMARY]
GO

/****** 7. Bảng Sản Phẩm ******/
CREATE TABLE [dbo].[SanPham](
	[MaSanPham] [int] IDENTITY(1,1) NOT NULL,
	[TenSanPham] [nvarchar](200) NULL,
	[GiaBan] [decimal](18, 0) NULL,
	[GiaGoc] [decimal](18, 0) NULL,
	[MoTa] [nvarchar](max) NULL,
	[ThongSoKyThuat] [nvarchar](max) NULL,
	[NgayCapNhat] [datetime] DEFAULT GETDATE(),
	[HinhAnh] [nvarchar](500) NULL,
	[SoLuongTon] [int] NULL,
	[MaDanhMuc] [int] NULL,
	[MaThuongHieu] [int] NULL,
	[BaoHanh] [int] NULL, 
	[SanPhamMoi] [bit] NULL,
	[KhuyenMai] [bit] NULL,
	[TrangThai] [bit] DEFAULT 1,
 CONSTRAINT [PK_SanPham] PRIMARY KEY CLUSTERED ([MaSanPham] ASC)
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

/****** 8. Bảng Khách Hàng (Frontend) ******/
CREATE TABLE [dbo].[KhachHang](
	[MaKH] [int] IDENTITY(1,1) NOT NULL,
	[HoTen] [nvarchar](100) NULL,
	[NgaySinh] [datetime] NULL,
	[GioiTinh] [nvarchar](10) NULL,
	[DienThoai] [varchar](20) NULL,
	[Email] [varchar](100) NULL,
	[DiaChi] [nvarchar](200) NULL,
	[TaiKhoan] [varchar](50) NOT NULL UNIQUE,
	[MatKhau] [nvarchar](50) NOT NULL,
	[NgayDangKy] [datetime] DEFAULT GETDATE(),
    [TrangThai] [bit] DEFAULT 1, -- 1: Hoạt động, 0: Khóa
 CONSTRAINT [PK_KhachHang] PRIMARY KEY CLUSTERED ([MaKH] ASC)
) ON [PRIMARY]
GO

/****** 9. Bảng Đơn Hàng ******/
CREATE TABLE [dbo].[DonHang](
	[MaDonHang] [int] IDENTITY(1,1) NOT NULL,
	[MaKH] [int] NULL,
	[NgayDat] [datetime] DEFAULT GETDATE(),
	[NgayGiao] [datetime] NULL,
	[DiaChiGiao] [nvarchar](300) NULL,
	[TongTien] [decimal](18, 0) DEFAULT 0,
	[PhuongThucThanhToan] [nvarchar](50) NULL,
	[TrangThaiThanhToan] [bit] DEFAULT 0,
	[TrangThaiDonHang] [int] DEFAULT 0, -- 0: Chờ xử lý, 1: Đang giao, 2: Đã giao, 3: Đã hủy
	[GhiChu] [nvarchar](500) NULL,
 CONSTRAINT [PK_DonHang] PRIMARY KEY CLUSTERED ([MaDonHang] ASC)
) ON [PRIMARY]
GO

/****** 10. Bảng Chi Tiết Đơn Hàng ******/
CREATE TABLE [dbo].[ChiTietDonHang](
	[MaDonHang] [int] NOT NULL,
	[MaSanPham] [int] NOT NULL,
	[SoLuong] [int] NULL,
	[DonGia] [decimal](18, 0) NULL,
	[ThanhTien] [decimal](18, 0) NULL,
 CONSTRAINT [PK_ChiTietDonHang] PRIMARY KEY CLUSTERED ([MaDonHang] ASC, [MaSanPham] ASC)
) ON [PRIMARY]
GO

/****** 11. Bảng Đánh Giá ******/
CREATE TABLE [dbo].[DanhGia](
	[MaDanhGia] [int] IDENTITY(1,1) NOT NULL,
	[MaSanPham] [int] NULL,
	[MaKH] [int] NULL,
	[DiemDanhGia] [int] NULL, -- 1-5 sao
	[NoiDung] [nvarchar](1000) NULL,
	[NgayDanhGia] [datetime] DEFAULT GETDATE(),
 CONSTRAINT [PK_DanhGia] PRIMARY KEY CLUSTERED ([MaDanhGia] ASC)
) ON [PRIMARY]
GO

/****** 12.Bảng Nhà Cung Cấp  ******/
CREATE TABLE [dbo].[NhaCungCap](
    [MaNCC] [int] IDENTITY(1,1) NOT NULL,
    [TenNCC] [nvarchar](200) NOT NULL,
    [DienThoai] [varchar](20) NULL,
    [Email] [varchar](100) NULL,
    [DiaChi] [nvarchar](200) NULL,
 CONSTRAINT [PK_NhaCungCap] PRIMARY KEY CLUSTERED ([MaNCC] ASC)
)
GO
/****** 13. Bảng Phiếu Nhập ******/
CREATE TABLE [dbo].[PhieuNhap](
    [MaPhieuNhap] [int] IDENTITY(1,1) NOT NULL,
    [MaNCC] [int] NULL,
    [MaNV] [int] NULL, 
    [NgayNhap] [datetime] DEFAULT GETDATE(),
    [TongTien] [decimal](18, 0) DEFAULT 0,
    [GhiChu] [nvarchar](500) NULL,
 CONSTRAINT [PK_PhieuNhap] PRIMARY KEY CLUSTERED ([MaPhieuNhap] ASC)
)
GO
/****** 14. Bảng Chi Tiết Phiếu Nhập ******/
CREATE TABLE [dbo].[ChiTietPhieuNhap](
    [MaPhieuNhap] [int] NOT NULL,
    [MaSanPham] [int] NOT NULL,
    [SoLuong] [int] NOT NULL CHECK ([SoLuong] > 0),
    [GiaNhap] [decimal](18, 0) NOT NULL CHECK ([GiaNhap] >= 0),
    [ThanhTien] [decimal](18, 0) NULL,
 CONSTRAINT [PK_ChiTietPhieuNhap] PRIMARY KEY CLUSTERED ([MaPhieuNhap] ASC, [MaSanPham] ASC)
)
GO
/****** 15. Bảng Lịch Sử Đơn Hàng ******/
CREATE TABLE [dbo].[LichSuDonHang](
    [MaLichSu] [int] IDENTITY(1,1) NOT NULL,
    [MaDonHang] [int] NOT NULL,
    [TrangThaiCu] [int] NULL,
    [TrangThaiMoi] [int] NOT NULL,
    [ThoiGian] [datetime] DEFAULT GETDATE(),
    [NguoiThucHien] [nvarchar](100) NULL, 
    [GhiChu] [nvarchar](200) NULL,
 CONSTRAINT [PK_LichSuDonHang] PRIMARY KEY CLUSTERED ([MaLichSu] ASC)
)
GO
/****** 16. Bảng Nhật Ký Hệ Thống ******/
CREATE TABLE [dbo].[NhatKyHeThong](
    [MaLog] [bigint] IDENTITY(1,1) NOT NULL,
    [TaiKhoan] [varchar](50) NULL,
    [HanhDong] [nvarchar](100) NULL, 
    [ChiTiet] [nvarchar](max) NULL,
    [ThoiGian] [datetime] DEFAULT GETDATE(),
    [IPAddress] [varchar](50) NULL,
 CONSTRAINT [PK_NhatKyHeThong] PRIMARY KEY CLUSTERED ([MaLog] ASC)
)
GO

/* =============================================
   PHẦN 2: TẠO KHÓA NGOẠI (FOREIGN KEYS)
   ============================================= */
ALTER TABLE [dbo].[NhanVien] WITH CHECK ADD CONSTRAINT [FK_NhanVien_ChucVu] FOREIGN KEY([MaChucVu]) REFERENCES [dbo].[ChucVu] ([MaChucVu])
ALTER TABLE [dbo].[PhanQuyen] WITH CHECK ADD CONSTRAINT [FK_PhanQuyen_ChucVu] FOREIGN KEY([MaChucVu]) REFERENCES [dbo].[ChucVu] ([MaChucVu])
ALTER TABLE [dbo].[PhanQuyen] WITH CHECK ADD CONSTRAINT [FK_PhanQuyen_ChucNang] FOREIGN KEY([MaChucNang]) REFERENCES [dbo].[ChucNang] ([MaChucNang])
ALTER TABLE [dbo].[SanPham] WITH CHECK ADD CONSTRAINT [FK_SanPham_DanhMuc] FOREIGN KEY([MaDanhMuc]) REFERENCES [dbo].[DanhMuc] ([MaDanhMuc])
ALTER TABLE [dbo].[SanPham] WITH CHECK ADD CONSTRAINT [FK_SanPham_ThuongHieu] FOREIGN KEY([MaThuongHieu]) REFERENCES [dbo].[ThuongHieu] ([MaThuongHieu])
ALTER TABLE [dbo].[DonHang] WITH CHECK ADD CONSTRAINT [FK_DonHang_KhachHang] FOREIGN KEY([MaKH]) REFERENCES [dbo].[KhachHang] ([MaKH])
ALTER TABLE [dbo].[ChiTietDonHang] WITH CHECK ADD CONSTRAINT [FK_ChiTietDonHang_DonHang] FOREIGN KEY([MaDonHang]) REFERENCES [dbo].[DonHang] ([MaDonHang])
ALTER TABLE [dbo].[ChiTietDonHang] WITH CHECK ADD CONSTRAINT [FK_ChiTietDonHang_SanPham] FOREIGN KEY([MaSanPham]) REFERENCES [dbo].[SanPham] ([MaSanPham])
ALTER TABLE [dbo].[DanhGia] WITH CHECK ADD CONSTRAINT [FK_DanhGia_SanPham] FOREIGN KEY([MaSanPham]) REFERENCES [dbo].[SanPham] ([MaSanPham])
ALTER TABLE [dbo].[DanhGia] WITH CHECK ADD CONSTRAINT [FK_DanhGia_KhachHang] FOREIGN KEY([MaKH]) REFERENCES [dbo].[KhachHang] ([MaKH])
ALTER TABLE [dbo].[PhieuNhap] WITH CHECK ADD CONSTRAINT [FK_PhieuNhap_NhaCungCap] FOREIGN KEY([MaNCC]) REFERENCES [dbo].[NhaCungCap] ([MaNCC])
ALTER TABLE [dbo].[PhieuNhap] WITH CHECK ADD CONSTRAINT [FK_PhieuNhap_NhanVien] FOREIGN KEY([MaNV]) REFERENCES [dbo].[NhanVien] ([MaNV])
ALTER TABLE [dbo].[ChiTietPhieuNhap] WITH CHECK ADD CONSTRAINT [FK_ChiTietPN_PhieuNhap] FOREIGN KEY([MaPhieuNhap]) REFERENCES [dbo].[PhieuNhap] ([MaPhieuNhap])
ALTER TABLE [dbo].[ChiTietPhieuNhap] WITH CHECK ADD CONSTRAINT [FK_ChiTietPN_SanPham] FOREIGN KEY([MaSanPham]) REFERENCES [dbo].[SanPham] ([MaSanPham])
ALTER TABLE [dbo].[LichSuDonHang] WITH CHECK ADD CONSTRAINT [FK_LichSuDH_DonHang] FOREIGN KEY([MaDonHang]) REFERENCES [dbo].[DonHang] ([MaDonHang])
GO

/* =============================================
   PHẦN 3: INSERT DỮ LIỆU MẪU
   ============================================= */

-- A. Dữ liệu Danh Mục (15 mục)
SET IDENTITY_INSERT [dbo].[DanhMuc] ON 
INSERT [dbo].[DanhMuc] ([MaDanhMuc], [TenDanhMuc], [MoTa]) VALUES 
(1, N'Laptop', N'Máy tính xách tay các loại'),
(2, N'Máy lạnh', N'Điều hòa không khí'),
(3, N'Máy giặt', N'Máy giặt gia dụng'),
(4, N'Tủ lạnh', N'Tủ lạnh các loại'),
(5, N'Tivi', N'Smart TV, Android TV'),
(6, N'Máy hút bụi', N'Máy hút bụi gia đình'),
(7, N'Điện thoại', N'Smartphone các hãng'),
(8, N'Loa', N'Loa bluetooth, loa kéo'),
(9, N'Tai nghe', N'Tai nghe có dây, không dây'),
(10, N'Máy ảnh', N'Máy ảnh kỹ thuật số'),
(11, N'Bếp điện', N'Bếp từ, bếp hồng ngoại'),
(12, N'Nồi cơm điện', N'Nồi cơm điện tử'),
(13, N'Quạt điện', N'Quạt đứng, quạt trần'),
(14, N'Máy lọc nước', N'Máy lọc nước gia đình'),
(15, N'Máy xay sinh tố', N'Máy xay đa năng')
SET IDENTITY_INSERT [dbo].[DanhMuc] OFF
GO

-- B. Dữ liệu Thương Hiệu (15 hãng)
SET IDENTITY_INSERT [dbo].[ThuongHieu] ON 
INSERT [dbo].[ThuongHieu] ([MaThuongHieu], [TenThuongHieu], [QuocGia], [Website], [DienThoai]) VALUES 
(1, N'Samsung', N'Hàn Quốc', N'www.samsung.com/vn', N'1800588889'),
(2, N'LG', N'Hàn Quốc', N'www.lg.com/vn', N'1800545454'),
(3, N'Sony', N'Nhật Bản', N'www.sony.com.vn', N'1800123456'),
(4, N'Panasonic', N'Nhật Bản', N'www.panasonic.com/vn', N'1800545457'),
(5, N'Toshiba', N'Nhật Bản', N'www.toshiba.com.vn', N'1900232324'),
(6, N'Dell', N'Mỹ', N'www.dell.com/vn', N'1800545588'),
(7, N'HP', N'Mỹ', N'www.hp.com/vn', N'1900000000'),
(8, N'Apple', N'Mỹ', N'www.apple.com/vn', N'1800207888'),
(9, N'Asus', N'Đài Loan', N'www.asus.com/vn', N'1800555582'),
(10, N'Acer', N'Đài Loan', N'www.acer.com/vn', N'1800233119'),
(11, N'Xiaomi', N'Trung Quốc', N'www.mi.com/vn', N'1900232310'),
(12, N'Oppo', N'Trung Quốc', N'www.oppo.com/vn', N'1900545463'),
(13, N'Daikin', N'Nhật Bản', N'www.daikin.com.vn', N'1900545499'),
(14, N'Electrolux', N'Thụy Điển', N'www.electrolux.vn', N'1800545426'),
(15, N'Aqua', N'Nhật Bản', N'www.aqua-japan.com.vn', N'1900232389')
SET IDENTITY_INSERT [dbo].[ThuongHieu] OFF
GO

-- C. Dữ liệu Sản Phẩm (15 sản phẩm)
SET IDENTITY_INSERT [dbo].[SanPham] ON 
INSERT [dbo].[SanPham] ([MaSanPham], [TenSanPham], [GiaBan], [GiaGoc], [MoTa], [ThongSoKyThuat], [NgayCapNhat], [HinhAnh], [SoLuongTon], [MaDanhMuc], [MaThuongHieu], [BaoHanh], [SanPhamMoi], [KhuyenMai], [TrangThai]) VALUES 
(1, N'Laptop Dell Inspiron 15 3520', CAST(15990000 AS Decimal(18, 0)), CAST(17990000 AS Decimal(18, 0)), N'Laptop Dell Inspiron 15 3520 với hiệu năng mạnh mẽ, thiết kế tinh tế', N'CPU: Intel Core i5-1235U, RAM: 8GB DDR4, Ổ cứng: 512GB SSD, Màn hình: 15.6 inch FHD', CAST(N'2025-01-15T00:00:00.000' AS DateTime), N'https://cdn.tgdd.vn/Products/Images/44/325242/Slider/dell-inspiron-15-3520-i5-1235u-16gb-512gb-120hz-officehs-win11-n5i5052w1638557748484267591.jpg', 25, 1, 6, 12, 1, 1, 1),
(2, N'Máy lạnh Samsung Inverter 1.5 HP', CAST(9990000 AS Decimal(18, 0)), CAST(12990000 AS Decimal(18, 0)), N'Máy lạnh Samsung công nghệ Inverter tiết kiệm điện', N'Công suất: 1.5 HP, Công nghệ: Inverter, Diện tích làm lạnh: 15-20m2', CAST(N'2025-01-10T00:00:00.000' AS DateTime), N'https://cdn.tgdd.vn/Products/Images/2002/217443/samsung-ar13tyhycwknsv-1-1-700x467.jpg', 15, 2, 1, 24, 1, 1, 1),
(3, N'Máy giặt LG Inverter 9kg', CAST(7490000 AS Decimal(18, 0)), CAST(8990000 AS Decimal(18, 0)), N'Máy giặt LG cửa trước, công nghệ AI DD', N'Khối lượng giặt: 9kg, Công nghệ: Inverter, AI DD, Loại: Cửa trước', CAST(N'2025-01-12T00:00:00.000' AS DateTime), N'https://cdn.tgdd.vn/Products/Images/1944/321182/lg-ai-dd-inverter-9-kg-fb1209s6m-1-1-700x467.jpg', 20, 3, 2, 24, 1, 1, 1),
(4, N'Tủ lạnh Samsung Inverter 236L', CAST(6290000 AS Decimal(18, 0)), CAST(7290000 AS Decimal(18, 0)), N'Tủ lạnh Samsung 2 cửa, công nghệ Inverter tiết kiệm điện', N'Dung tích: 236L, Công nghệ: Inverter, Digital Inverter, Loại: 2 cửa', CAST(N'2025-01-08T00:00:00.000' AS DateTime), N'https://cdn.tgdd.vn/Products/Images/1943/220325/Slider/samsung-rt22m4032by-sv-140821-0917590.jpg', 30, 4, 1, 12, 1, 0, 1),
(5, N'Smart Tivi Samsung 43 inch 4K', CAST(8990000 AS Decimal(18, 0)), CAST(10990000 AS Decimal(18, 0)), N'Smart TV Samsung 4K, hỗ trợ HDR10+', N'Kích thước: 43 inch, Độ phân giải: 4K UHD, Hệ điều hành: Tizen, HDR10+', CAST(N'2025-01-14T00:00:00.000' AS DateTime), N'https://cdnv2.tgdd.vn/mwg-static/dmx/Products/Images/1942/333254/smart-tivi-samsung-4k-crystal-uhd-43-inch-ua43du7000-1-638702188461816227-700x467.jpg', 18, 5, 1, 24, 1, 1, 1),
(6, N'Máy hút bụi Philips FC6149', CAST(2490000 AS Decimal(18, 0)), CAST(2990000 AS Decimal(18, 0)), N'Máy hút bụi cầm tay không dây Philips', N'Loại: Không dây, Pin: 25 phút, Công suất: 10.8V', CAST(N'2025-01-11T00:00:00.000' AS DateTime), N'https://img.alicdn.com/imgextra/i4/183888772/TB2P6LPeFXXXXc8XXXXXXXXXXXX_!!183888772.jpg_600x600.jpg_.webp', 40, 6, 14, 12, 0, 1, 1),
(7, N'iPhone 15 Pro Max 256GB', CAST(32990000 AS Decimal(18, 0)), CAST(34990000 AS Decimal(18, 0)), N'iPhone 15 Pro Max với chip A17 Pro mạnh mẽ', N'Màn hình: 6.7 inch Super Retina XDR, Chip: A17 Pro, RAM: 8GB, Camera: 48MP', CAST(N'2025-01-16T00:00:00.000' AS DateTime), N'https://cdn.tgdd.vn/Products/Images/42/299033/iphone-15-pro-130923-102854.jpg', 12, 7, 8, 12, 1, 0, 1),
(8, N'Laptop Asus Vivobook 15 X1504VA', CAST(13490000 AS Decimal(18, 0)), CAST(14990000 AS Decimal(18, 0)), N'Laptop Asus Vivobook thiết kế mỏng nhẹ', N'CPU: Intel Core i5-1335U, RAM: 8GB, SSD: 512GB, Màn hình: 15.6 inch FHD', CAST(N'2025-01-13T00:00:00.000' AS DateTime), N'https://product.hstatic.net/200000680839/product/asus-vivobook-15-x1504va-nj023w-thumb-600x600_2185192836324c4c84e39a4931ba134e_1024x1024.jpg', 22, 1, 9, 24, 1, 1, 1),
(9, N'Máy lạnh Daikin Inverter 1 HP', CAST(8590000 AS Decimal(18, 0)), CAST(9990000 AS Decimal(18, 0)), N'Máy lạnh Daikin tiết kiệm điện, vận hành êm', N'Công suất: 1 HP, Công nghệ: Inverter, Diện tích: 10-15m2', CAST(N'2025-01-09T00:00:00.000' AS DateTime), N'https://thegioidienmay247.vn/wp-content/uploads/2020/02/may-lanh-daikin-inverter-1-hp-atkq25tavmv.jpg', 16, 2, 13, 36, 1, 1, 1),
(10, N'Tủ lạnh LG Inverter 315L', CAST(9290000 AS Decimal(18, 0)), CAST(10990000 AS Decimal(18, 0)), N'Tủ lạnh LG 2 cửa, công nghệ Linear Inverter', N'Dung tích: 315L, Công nghệ: Linear Inverter, Loại: 2 cửa', CAST(N'2025-01-07T00:00:00.000' AS DateTime), N'https://cdn.tgdd.vn/Products/Images/1943/273360/Slider/lg-inverter-315-lit-gn-m312bl637958289359094118.jpg', 25, 4, 2, 12, 0, 1, 1),
(11, N'Smart Tivi LG 55 inch 4K OLED', CAST(29990000 AS Decimal(18, 0)), CAST(34990000 AS Decimal(18, 0)), N'Smart TV LG OLED 4K với màu sắc hoàn hảo', N'Kích thước: 55 inch, Công nghệ: OLED, Độ phân giải: 4K, webOS', CAST(N'2025-01-15T00:00:00.000' AS DateTime), N'https://cdn.tgdd.vn/Products/Images/1942/306573/smart-tivi-oled-lg-4k-55-inch-55a3psa-1-700x467.jpg', 8, 5, 2, 24, 1, 1, 1),
(12, N'Điện thoại Samsung Galaxy S24 Ultra 256GB', CAST(28990000 AS Decimal(18, 0)), CAST(31990000 AS Decimal(18, 0)), N'Samsung Galaxy S24 Ultra với S Pen và AI', N'Màn hình: 6.8 inch Dynamic AMOLED, Chip: Snapdragon 8 Gen 3, RAM: 12GB', CAST(N'2025-01-16T00:00:00.000' AS DateTime), N'https://cdn.tgdd.vn/Products/Images/42/307174/Slider/samsung-galaxy-s24-ultra-5g-thumb-youtube-1020x570.jpg', 15, 7, 1, 12, 1, 1, 1),
(13, N'Máy giặt Toshiba Inverter 9.5kg', CAST(6990000 AS Decimal(18, 0)), CAST(8490000 AS Decimal(18, 0)), N'Máy giặt Toshiba cửa trên, công nghệ DD Inverter', N'Khối lượng: 9.5kg, Công nghệ: DD Inverter, Loại: Cửa trên', CAST(N'2025-01-11T00:00:00.000' AS DateTime), N'https://cdn.tgdd.vn/2025/11/timerseo/316764-600x600-1.jpg', 18, 3, 5, 12, 0, 1, 1),
(14, N'Bếp từ đôi Electrolux EHI7280BA', CAST(5990000 AS Decimal(18, 0)), CAST(6990000 AS Decimal(18, 0)), N'Bếp từ đôi Electrolux mặt kính chịu nhiệt', N'Số bếp: 2 vùng nấu, Công suất: 3600W, Mặt kính Schott Ceran', CAST(N'2025-01-10T00:00:00.000' AS DateTime), N'https://omori.vn/wp-content/uploads/2021/09/thietke.jpg', 30, 11, 14, 24, 0, 0, 1),
(15, N'Nồi cơm điện tử Panasonic 1.8L', CAST(2290000 AS Decimal(18, 0)), CAST(2790000 AS Decimal(18, 0)), N'Nồi cơm điện tử Panasonic công nghệ IH', N'Dung tích: 1.8L, Công nghệ: IH, Lòng nồi chống dính', CAST(N'2025-01-09T00:00:00.000' AS DateTime), N'https://cdn.tgdd.vn/Products/Images/1922/293958/panasonic-sr-cp188nram-1-700x467.jpg', 35, 12, 4, 12, 0, 1, 1)
SET IDENTITY_INSERT [dbo].[SanPham] OFF
GO

-- D. Dữ liệu Khách Hàng (3 khách)
SET IDENTITY_INSERT [dbo].[KhachHang] ON 
INSERT [dbo].[KhachHang] ([MaKH], [HoTen], [NgaySinh], [GioiTinh], [DienThoai], [Email], [DiaChi], [TaiKhoan], [MatKhau], [NgayDangKy]) VALUES 
(1, N'Nguyễn Văn An', CAST(N'1990-05-15T00:00:00.000' AS DateTime), N'Nam', N'0901234567', N'nguyenvanan@gmail.com', N'123 Lê Lợi, Q.1, TP.HCM', N'anvn', N'123456', CAST(N'2024-12-01T00:00:00.000' AS DateTime)),
(2, N'Trần Thị Bình', CAST(N'1995-08-20T00:00:00.000' AS DateTime), N'Nữ', N'0912345678', N'tranthibinh@gmail.com', N'456 Nguyễn Huệ, Q.1, TP.HCM', N'binhtt', N'123456', CAST(N'2024-12-05T00:00:00.000' AS DateTime)),
(3, N'Phạm Minh Cường', CAST(N'1988-03-10T00:00:00.000' AS DateTime), N'Nam', N'0923456789', N'phamminhcuong@gmail.com', N'789 Điện Biên Phủ, Q.3, TP.HCM', N'cuongpm', N'123456', CAST(N'2024-12-10T00:00:00.000' AS DateTime))
SET IDENTITY_INSERT [dbo].[KhachHang] OFF
GO

-- E. Dữ liệu Admin & Phân quyền (Data cho Backend)
-- 1. Chức Vụ
INSERT INTO [ChucVu] (TenChucVu, MoTa) VALUES 
(N'Admin', N'Quản trị viên'), (N'Nhân viên bán hàng', N'Sales'), (N'Nhân viên kho', N'Warehouse');
-- 2. Chức Năng
INSERT INTO [ChucNang] (MaChucNang, TenChucNang) VALUES 
('QL_SANPHAM', N'Quản lý Sản phẩm'), ('QL_DONHANG', N'Quản lý Đơn hàng'), 
('QL_KHACHHANG', N'Quản lý Khách hàng'), ('BAOCAO', N'Xem Báo cáo'),
('QL_KHO', N'Quản lý Nhập kho'), ('THONGKE', N'Thống kê Doanh thu'),
('SAOLUU', N'Sao lưu Hệ thống');
-- 3. Phân Quyền
INSERT INTO [PhanQuyen] (MaChucVu, MaChucNang, Xem, Them, Sua, Xoa) VALUES 
(1, 'QL_SANPHAM', 1, 1, 1, 1), (1, 'QL_DONHANG', 1, 1, 1, 1), (1, 'BAOCAO', 1, 1, 1, 1),
(2, 'QL_SANPHAM', 1, 0, 0, 0), (2, 'QL_DONHANG', 1, 1, 1, 0); -- Sales bị hạn chế quyền
-- 4. Nhân Viên
INSERT INTO [NhanVien] (HoTen, TaiKhoan, MatKhau, MaChucVu, Email) VALUES 
(N'Quản Trị Viên', 'admin', 'admin123', 1, 'admin@shop.com'),
(N'Nhân Viên A', 'staff', '123456', 2, 'staff@shop.com');
GO
UPDATE NhanVien
SET MatKhau = 'e00cf25ad478d10edc3c2e71d6f463e73b22b4065e92c68f142d17c762c9535c' -- Chuỗi Hash của 'admin123'
WHERE TaiKhoan = 'admin' AND MaChucVu = 1;

SELECT MaNV, TaiKhoan, MatKhau, MaChucVu, TrangThai 
FROM NhanVien 
WHERE TaiKhoan = 'admin';
-- F. Dữ liệu Đơn Hàng (3 đơn)
SET IDENTITY_INSERT [dbo].[DonHang] ON 
INSERT [dbo].[DonHang] ([MaDonHang], [MaKH], [NgayDat], [NgayGiao], [DiaChiGiao], [TongTien], [PhuongThucThanhToan], [TrangThaiThanhToan], [TrangThaiDonHang], [GhiChu]) VALUES 
(1, 1, CAST(N'2025-01-16T10:30:00.000' AS DateTime), NULL, N'123 Lê Lợi, Q.1, TP.HCM', CAST(24480000 AS Decimal(18, 0)), N'Chuyển khoản', 0, 0, N'Giao hàng giờ hành chính'),
(2, 2, CAST(N'2025-01-15T14:20:00.000' AS DateTime), CAST(N'2025-01-17T00:00:00.000' AS DateTime), N'456 Nguyễn Huệ, Q.1, TP.HCM', CAST(17480000 AS Decimal(18, 0)), N'Tiền mặt', 0, 1, NULL),
(3, 3, CAST(N'2025-01-14T09:15:00.000' AS DateTime), CAST(N'2025-01-16T00:00:00.000' AS DateTime), N'789 Điện Biên Phủ, Q.3, TP.HCM', CAST(8990000 AS Decimal(18, 0)), N'Tiền mặt', 1, 2, N'Đã giao thành công')
SET IDENTITY_INSERT [dbo].[DonHang] OFF
GO

-- G. Dữ liệu Chi Tiết Đơn Hàng
INSERT [dbo].[ChiTietDonHang] ([MaDonHang], [MaSanPham], [SoLuong], [DonGia], [ThanhTien]) VALUES 
(1, 1, 1, CAST(15990000 AS Decimal(18, 0)), CAST(15990000 AS Decimal(18, 0))),
(1, 5, 1, CAST(8990000 AS Decimal(18, 0)), CAST(8990000 AS Decimal(18, 0))),
(2, 3, 1, CAST(7490000 AS Decimal(18, 0)), CAST(7490000 AS Decimal(18, 0))),
(2, 2, 1, CAST(9990000 AS Decimal(18, 0)), CAST(9990000 AS Decimal(18, 0))),
(3, 5, 1, CAST(8990000 AS Decimal(18, 0)), CAST(8990000 AS Decimal(18, 0)))
GO

/* =============================================
   PHẦN 4: FUNCTIONS & TRIGGERS
   ============================================= */

-- FN: Tính tỷ lệ giảm giá (%) hiển thị trên Web
CREATE FUNCTION fn_TinhTyLeGiamGia(@GiaGoc DECIMAL(18, 0), @GiaBan DECIMAL(18, 0))
RETURNS DECIMAL(5, 2) AS
BEGIN
    IF @GiaGoc <= 0 OR @GiaBan >= @GiaGoc RETURN 0;
    RETURN (@GiaGoc - @GiaBan) * 100.0 / @GiaGoc;
END
GO

-- TR1: Trigger tự động tính Tổng tiền Đơn hàng
CREATE TRIGGER trg_CapNhatTongTienDonHang ON ChiTietDonHang AFTER INSERT, UPDATE, DELETE AS
BEGIN
    -- Update khi thêm/sửa
    UPDATE DH SET DH.TongTien = (SELECT ISNULL(SUM(ThanhTien), 0) FROM ChiTietDonHang WHERE MaDonHang = DH.MaDonHang)
    FROM DonHang DH JOIN INSERTED I ON DH.MaDonHang = I.MaDonHang;
    -- Update khi xóa
    UPDATE DH SET DH.TongTien = (SELECT ISNULL(SUM(ThanhTien), 0) FROM ChiTietDonHang WHERE MaDonHang = DH.MaDonHang)
    FROM DonHang DH JOIN DELETED D ON DH.MaDonHang = D.MaDonHang WHERE DH.MaDonHang NOT IN (SELECT MaDonHang FROM INSERTED);
END
GO

-- TR2: Trigger Quản lý Kho (Giảm tồn khi bán)
CREATE TRIGGER trg_GiamSoLuongTon ON ChiTietDonHang AFTER INSERT, UPDATE AS
BEGIN
    SET NOCOUNT ON;
    -- Hoàn lại số lượng cũ (nếu UPDATE)
    UPDATE SP SET SP.SoLuongTon = SP.SoLuongTon + D.SoLuong
    FROM SanPham SP JOIN DELETED D ON SP.MaSanPham = D.MaSanPham WHERE EXISTS (SELECT 1 FROM INSERTED);
    -- Trừ số lượng mới
    UPDATE SP SET SP.SoLuongTon = SP.SoLuongTon - I.SoLuong
    FROM SanPham SP JOIN INSERTED I ON SP.MaSanPham = I.MaSanPham;
    -- Cập nhật trạng thái
    UPDATE SanPham SET TrangThai = 0 WHERE SoLuongTon <= 0 AND TrangThai = 1;
END
GO

-- TR3: Trigger Logic Ngày Giao
CREATE TRIGGER trg_KiemTraNgayGiao ON DonHang AFTER INSERT, UPDATE AS
BEGIN
    IF EXISTS (SELECT 1 FROM INSERTED WHERE NgayGiao IS NOT NULL AND NgayGiao < NgayDat)
    BEGIN
        RAISERROR(N'Ngày giao hàng không hợp lệ (nhỏ hơn ngày đặt)!', 16, 1); ROLLBACK;
    END
END
GO

-- TR4: Trigger Logic Giá Bán
CREATE TRIGGER trg_KiemTraGiaSanPham ON SanPham AFTER INSERT, UPDATE AS
BEGIN
    IF EXISTS (SELECT 1 FROM INSERTED WHERE GiaBan > GiaGoc)
    BEGIN
        RAISERROR(N'Giá bán không được lớn hơn giá gốc!', 16, 1); ROLLBACK;
    END
END
GO
-- TR5: Trigger Logic Cập Nhật Tồn Kho Khi Nhập
CREATE TRIGGER trg_CapNhatTonKho_KhiNhap
ON ChiTietPhieuNhap
AFTER INSERT
AS
BEGIN
    UPDATE SP
    SET SP.SoLuongTon = ISNULL(SP.SoLuongTon, 0) + I.SoLuong,
        SP.GiaGoc = I.GiaNhap 
    FROM SanPham SP
    INNER JOIN INSERTED I ON SP.MaSanPham = I.MaSanPham;
    
    UPDATE PN
    SET PN.TongTien = (SELECT SUM(ThanhTien) FROM ChiTietPhieuNhap WHERE MaPhieuNhap = PN.MaPhieuNhap)
    FROM PhieuNhap PN
    INNER JOIN INSERTED I ON PN.MaPhieuNhap = I.MaPhieuNhap;
END
GO
-- TR6: Trigger theo dõi trạng thái đơn hàng
CREATE TRIGGER trg_TheoDoiTrangThaiDonHang
ON DonHang
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(TrangThaiDonHang)
    BEGIN
        INSERT INTO LichSuDonHang (MaDonHang, TrangThaiCu, TrangThaiMoi, ThoiGian, NguoiThucHien, GhiChu)
        SELECT 
            I.MaDonHang, 
            D.TrangThaiDonHang, 
            I.TrangThaiDonHang, 
            GETDATE(), 
            N'Hệ thống/Admin', 
            CASE 
                WHEN I.TrangThaiDonHang = 2 THEN N'Đơn hàng đã hoàn tất'
                WHEN I.TrangThaiDonHang = 3 THEN N'Đơn hàng đã bị hủy'
                ELSE N'Cập nhật trạng thái'
            END
        FROM INSERTED I
        INNER JOIN DELETED D ON I.MaDonHang = D.MaDonHang
    END
END
GO
/* =============================================
   PHẦN 5: STORED PROCEDURES
   ============================================= */

-- SP1: Lấy danh sách sản phẩm (Hỗ trợ Phân trang & Tìm kiếm)
CREATE PROCEDURE sp_LaySanPhamPhanTrang
    @PageNumber INT = 1, @PageSize INT = 10,
    @MaDanhMuc INT = NULL, @MaThuongHieu INT = NULL,
    @SapXep INT = 0 -- 0: Mới, 1: Giá tăng, 2: Giá giảm
AS
BEGIN
    SELECT SP.*, DM.TenDanhMuc, TH.TenThuongHieu
    FROM SanPham SP
    LEFT JOIN DanhMuc DM ON SP.MaDanhMuc = DM.MaDanhMuc
    LEFT JOIN ThuongHieu TH ON SP.MaThuongHieu = TH.MaThuongHieu
    WHERE SP.TrangThai = 1
      AND (@MaDanhMuc IS NULL OR SP.MaDanhMuc = @MaDanhMuc)
      AND (@MaThuongHieu IS NULL OR SP.MaThuongHieu = @MaThuongHieu)
    ORDER BY 
        CASE WHEN @SapXep = 0 THEN SP.NgayCapNhat END DESC,
        CASE WHEN @SapXep = 1 THEN SP.GiaBan END ASC,
        CASE WHEN @SapXep = 2 THEN SP.GiaBan END DESC
    OFFSET (@PageNumber - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY;
END
GO

-- SP2: Khách hàng Đăng ký, Đăng nhập (Frontend)
CREATE OR ALTER PROCEDURE sp_KhachHangDangKy
    @TaiKhoan VARCHAR(50),
    @MatKhau NVARCHAR(50),
    @HoTen NVARCHAR(100),
    @Email VARCHAR(100),
    @DienThoai VARCHAR(20),
    @DiaChi NVARCHAR(200),
    @GioiTinh NVARCHAR(10),
    @NgaySinh DATE
AS
BEGIN
    -- Kiểm tra trùng tên tài khoản
    IF EXISTS (SELECT 1 FROM KhachHang WHERE TaiKhoan = @TaiKhoan)
    BEGIN
        SELECT -1 AS KetQua, N'Tài khoản đã tồn tại' AS ThongBao
        RETURN;
    END

    -- Kiểm tra trùng Email
    IF EXISTS (SELECT 1 FROM KhachHang WHERE Email = @Email)
    BEGIN
        SELECT -2 AS KetQua, N'Email đã được sử dụng' AS ThongBao
        RETURN;
    END

    -- Thêm mới khách hàng (Mặc định TrangThai = 1: Hoạt động)
    INSERT INTO KhachHang(TaiKhoan, MatKhau, HoTen, Email, DienThoai, DiaChi, GioiTinh, NgaySinh, NgayDangKy, TrangThai)
    VALUES(@TaiKhoan, @MatKhau, @HoTen, @Email, @DienThoai, @DiaChi, @GioiTinh, @NgaySinh, GETDATE(), 1)

    SELECT 1 AS KetQua, N'Đăng ký thành công' AS ThongBao
END
GO

CREATE OR ALTER PROCEDURE sp_KhachHangDangNhap
    @TaiKhoan VARCHAR(50),
    @MatKhau NVARCHAR(50)
AS
BEGIN
    DECLARE @MaKH INT
    DECLARE @TenHienThi NVARCHAR(100)
    DECLARE @TrangThai BIT

    -- Tìm kiếm thông tin người dùng
    SELECT TOP 1 
        @MaKH = MaKH, 
        @TenHienThi = HoTen, 
        @TrangThai = TrangThai
    FROM KhachHang 
    WHERE (TaiKhoan = @TaiKhoan OR Email = @TaiKhoan) -- Chấp nhận cả 2
      AND MatKhau = @MatKhau

    -- Kiểm tra kết quả
    IF @MaKH IS NULL
    BEGIN
        SELECT -1 AS KetQua, N'Tài khoản hoặc mật khẩu không đúng' AS ThongBao
        RETURN;
    END

    IF @TrangThai = 0
    BEGIN
        SELECT 0 AS KetQua, N'Tài khoản đã bị khóa' AS ThongBao
        RETURN;
    END

    -- Trả về kết quả thành công (KetQua = 1) để C# xử lý
    SELECT 1 AS KetQua, N'Đăng nhập thành công' AS ThongBao, @MaKH AS MaKH, @TenHienThi AS HoTen
END
GO

-- SP3: Nhân viên Đăng nhập (Backend)
CREATE PROCEDURE sp_NhanVienDangNhap @TaiKhoan VARCHAR(50), @MatKhau NVARCHAR(50) AS
BEGIN
    SELECT NV.MaNV, NV.HoTen, CV.TenChucVu 
    FROM NhanVien NV JOIN ChucVu CV ON NV.MaChucVu = CV.MaChucVu 
    WHERE NV.TaiKhoan = @TaiKhoan AND NV.MatKhau = @MatKhau AND NV.TrangThai = 1;
END
GO

-- SP4: Lấy quyền Nhân viên (Backend)
CREATE PROCEDURE sp_LayQuyenNhanVien @MaNV INT AS
BEGIN
    SELECT CN.MaChucNang, PQ.Xem, PQ.Them, PQ.Sua, PQ.Xoa
    FROM NhanVien NV
    JOIN PhanQuyen PQ ON NV.MaChucVu = PQ.MaChucVu
    JOIN ChucNang CN ON PQ.MaChucNang = CN.MaChucNang
    WHERE NV.MaNV = @MaNV;
END
GO

-- SP5: Tạo Đơn Hàng (Transaction)
CREATE PROCEDURE sp_TaoDonHangMoi
    @MaKH INT, @DiaChiGiao NVARCHAR(300), @PhuongThuc NVARCHAR(50),
    @ChiTietHang XML -- <Items><Item MaSP="1" SL="2"/><Item MaSP="3" SL="1"/></Items>
AS
BEGIN
    DECLARE @MaDonHang INT;
    INSERT INTO DonHang (MaKH, DiaChiGiao, PhuongThucThanhToan) VALUES (@MaKH, @DiaChiGiao, @PhuongThuc);
    SET @MaDonHang = SCOPE_IDENTITY();

    INSERT INTO ChiTietDonHang (MaDonHang, MaSanPham, SoLuong, DonGia, ThanhTien)
    SELECT @MaDonHang, T.c.value('@MaSP', 'INT'), T.c.value('@SL', 'INT'), SP.GiaBan, SP.GiaBan * T.c.value('@SL', 'INT')
    FROM @ChiTietHang.nodes('/Items/Item') AS T(c)
    JOIN SanPham SP ON SP.MaSanPham = T.c.value('@MaSP', 'INT');
    
    SELECT @MaDonHang AS MaDonHangMoi;
END
GO
-- SP6: [THỐNG KÊ] SP Mới
CREATE PROCEDURE sp_ThongKeDoanhThuThang
    @Nam INT
AS
BEGIN
    SELECT 
        THANG = MONTH(NgayDat),
        SO_DON_HANG = COUNT(MaDonHang),
        DOANH_THU = SUM(TongTien)
    FROM DonHang
    WHERE YEAR(NgayDat) = @Nam 
      AND TrangThaiDonHang = 2 -- Đã giao/Hoàn tất
      AND TrangThaiThanhToan = 1 
    GROUP BY MONTH(NgayDat)
    ORDER BY THANG;
END
GO
-- SP7: 
CREATE PROCEDURE sp_GhiLogBackup
    @NguoiThucHien VARCHAR(50),
    @NoiDung NVARCHAR(200)
AS
BEGIN
    INSERT INTO NhatKyHeThong (TaiKhoan, HanhDong, ChiTiet, IPAddress)
    VALUES (@NguoiThucHien, N'Sao lưu dữ liệu', @NoiDung, 'Localhost');
END
GO
--Sao Lưu
CREATE PROCEDURE sp_ThucHienSaoLuu
    @DuongDan NVARCHAR(500) -- Ví dụ: 'D:\Backup\QuanLyBanDienTu.bak'
AS
BEGIN
    -- 1. Thực hiện lệnh Backup
    BACKUP DATABASE [QuanLyBanDienTu] 
    TO DISK = @DuongDan 
    WITH FORMAT, MEDIANAME = 'SQLServerBackups', NAME = 'Full Backup of QuanLyBanDienTu';
    
    -- 2. Ghi log
    INSERT INTO NhatKyHeThong (TaiKhoan, HanhDong, ChiTiet, IPAddress)
    VALUES ('System', N'Sao lưu dữ liệu (Full)', N'Lưu tại: ' + @DuongDan, 'Localhost');
END
GO
--Phục Hồi
CREATE PROCEDURE sp_ThucHienPhucHoi
    @DuongDan NVARCHAR(500)
AS
BEGIN
    -- 1. Chuyển sang Single User để ngắt kết nối khác
    ALTER DATABASE [QuanLyBanDienTu] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    
    -- 2. Restore
    RESTORE DATABASE [QuanLyBanDienTu] 
    FROM DISK = @DuongDan 
    WITH REPLACE;
    
    -- 3. Chuyển lại Multi User
    ALTER DATABASE [QuanLyBanDienTu] SET MULTI_USER;
    
    -- 4. Ghi log (Có thể thất bại nếu DB vừa restore đè mất log, nhưng cứ thử)
    INSERT INTO NhatKyHeThong (TaiKhoan, HanhDong, ChiTiet, IPAddress)
    VALUES ('System', N'Phục hồi dữ liệu', N'Từ file: ' + @DuongDan, 'Localhost');
END
GO


DECLARE @DatabaseName NVARCHAR(128) = N'QuanLyBanDienTuDoAn';
-- Đường dẫn này cần được tạo ra và truyền vào từ C# (ví dụ: 'C:\SQLBackups\DienMayXanh\Backup_20251214_091800.bak')
DECLARE @BackupPath NVARCHAR(500) = @BackupPathParameter; 
-- Bước 1: Đưa database về chế độ SINGLE_USER để ngắt tất cả kết nối

ALTER DATABASE @DatabaseName
SET SINGLE_USER 
WITH ROLLBACK IMMEDIATE;

DECLARE @DatabaseName NVARCHAR(128) = N'QuanLyBanDienTu';
-- Đường dẫn này cần được tạo ra và truyền vào từ C# (ví dụ: 'C:\SQLBackups\DienMayXanh\TenFileBackupCanRestore.bak')
DECLARE @BackupFilePath NVARCHAR(500) = @RestoreFilePathParameter; 

RESTORE DATABASE @DatabaseName
FROM DISK = @BackupFilePath
WITH 
    REPLACE, -- Ghi đè database hiện tại
    STATS = 10;

	-- Bước 3: Đưa database về chế độ MULTI_USER
DECLARE @DatabaseName NVARCHAR(128) = N'QuanLyBanDienTu';

ALTER DATABASE @DatabaseName
SET MULTI_USER;