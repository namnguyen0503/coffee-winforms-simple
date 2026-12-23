-- ============================================================================
-- CoffeeShopDb - SQL Server Script (Port tu coffee (pc).sql ban goc)
-- Chay F5 trong SQL Server Management Studio (SSMS)
-- ============================================================================

USE master;
GO

IF DB_ID(N'CoffeeShopDb') IS NOT NULL
BEGIN
    ALTER DATABASE [CoffeeShopDb] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [CoffeeShopDb];
END
GO

CREATE DATABASE [CoffeeShopDb];
GO

USE [CoffeeShopDb];
GO

-- 1. categories (Danh muc san pham)
CREATE TABLE dbo.categories (
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(255) NOT NULL
);
GO

-- 2. products (San pham / Thuc don)
CREATE TABLE dbo.products (
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(255) NOT NULL,
    price DECIMAL(18,0) NOT NULL DEFAULT 0,
    category_id INT NOT NULL,
    image_url NVARCHAR(255) NULL DEFAULT N'',
    is_active BIT NOT NULL DEFAULT 1,
    status BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_products_categories FOREIGN KEY (category_id) REFERENCES dbo.categories(id)
);
GO

-- 3. ingredients (Kho nguyen lieu)
CREATE TABLE dbo.ingredients (
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(100) NOT NULL,
    unit NVARCHAR(20) NOT NULL,
    quantity DECIMAL(18,2) NOT NULL DEFAULT 0,
    min_quantity DECIMAL(18,2) NOT NULL DEFAULT 10,
    last_updated DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- 4. recipes (Cong thuc mon an / do uong)
CREATE TABLE dbo.recipes (
    id INT IDENTITY(1,1) PRIMARY KEY,
    product_id INT NOT NULL,
    ingredient_id INT NOT NULL,
    quantity_required DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_recipes_products FOREIGN KEY (product_id) REFERENCES dbo.products(id) ON DELETE CASCADE,
    CONSTRAINT FK_recipes_ingredients FOREIGN KEY (ingredient_id) REFERENCES dbo.ingredients(id)
);
GO

-- 5. users (Tai khoan he thong - mat khau ro cho do an sinh vien)
CREATE TABLE dbo.users (
    id INT IDENTITY(1,1) PRIMARY KEY,
    fullname NVARCHAR(100) NOT NULL,
    username NVARCHAR(50) NOT NULL UNIQUE,
    password NVARCHAR(100) NOT NULL,
    role NVARCHAR(20) NOT NULL DEFAULT N'staff', -- 'admin', 'staff', 'wh-staff'
    status BIT NOT NULL DEFAULT 1,
    status_work BIT NOT NULL DEFAULT 0,
    created_at DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- 6. inventory_log (Nhat ky nhap / xuat kho)
CREATE TABLE dbo.inventory_log (
    id INT IDENTITY(1,1) PRIMARY KEY,
    ingredient_id INT NOT NULL,
    type NVARCHAR(20) NOT NULL, -- 'import' hoac 'export'
    quantity DECIMAL(18,2) NOT NULL,
    cost DECIMAL(18,0) NOT NULL DEFAULT 0,
    note NVARCHAR(500) NULL,
    created_at DATETIME NOT NULL DEFAULT GETDATE(),
    user_id INT NULL,
    CONSTRAINT FK_inventory_log_ingredients FOREIGN KEY (ingredient_id) REFERENCES dbo.ingredients(id),
    CONSTRAINT FK_inventory_log_users FOREIGN KEY (user_id) REFERENCES dbo.users(id)
);
GO

-- 7. vouchers (Ma giam gia)
CREATE TABLE dbo.vouchers (
    id INT IDENTITY(1,1) PRIMARY KEY,
    code NVARCHAR(50) NOT NULL UNIQUE,
    discount_percent INT NOT NULL DEFAULT 0,
    description NVARCHAR(255) NULL,
    created_at DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- 8. work_schedules (Lich phan ca lam viec)
CREATE TABLE dbo.work_schedules (
    id INT IDENTITY(1,1) PRIMARY KEY,
    user_id INT NOT NULL,
    shift_date DATE NOT NULL,
    shift_type NVARCHAR(20) NOT NULL, -- 'morning', 'afternoon', 'evening'
    created_at DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_work_schedules_users FOREIGN KEY (user_id) REFERENCES dbo.users(id)
);
GO

-- 9. work_sessions (Ca lam viec / Mo ca - Chot ca)
CREATE TABLE dbo.work_sessions (
    id INT IDENTITY(1,1) PRIMARY KEY,
    user_id INT NOT NULL,
    start_time DATETIME NOT NULL DEFAULT GETDATE(),
    end_time DATETIME NULL,
    start_cash DECIMAL(18,0) NOT NULL DEFAULT 0,
    end_cash DECIMAL(18,0) NOT NULL DEFAULT 0,
    total_sales DECIMAL(18,0) NOT NULL DEFAULT 0,
    note NVARCHAR(500) NULL,
    status NVARCHAR(20) NOT NULL DEFAULT N'open', -- 'open' hoac 'closed'
    CONSTRAINT FK_work_sessions_users FOREIGN KEY (user_id) REFERENCES dbo.users(id)
);
GO

-- 10. orders (Hoa don)
CREATE TABLE dbo.orders (
    id INT IDENTITY(1,1) PRIMARY KEY,
    user_id INT NOT NULL,
    order_date DATETIME NOT NULL DEFAULT GETDATE(),
    total_price DECIMAL(18,0) NOT NULL DEFAULT 0,
    payment_method NVARCHAR(50) NOT NULL DEFAULT N'cash', -- 'cash' hoac 'transfer'
    status NVARCHAR(50) NOT NULL DEFAULT N'paid', -- 'paid' hoac 'cancelled'
    session_id INT NULL,
    voucher_code NVARCHAR(50) NULL,
    discount_percent DECIMAL(5,2) NOT NULL DEFAULT 0,
    final_amount DECIMAL(18,0) NOT NULL DEFAULT 0,
    CONSTRAINT FK_orders_users FOREIGN KEY (user_id) REFERENCES dbo.users(id),
    CONSTRAINT FK_orders_sessions FOREIGN KEY (session_id) REFERENCES dbo.work_sessions(id)
);
GO

-- 11. order_items (Chi tiet hoa don)
CREATE TABLE dbo.order_items (
    id INT IDENTITY(1,1) PRIMARY KEY,
    order_id INT NOT NULL,
    product_id INT NOT NULL,
    quantity INT NOT NULL,
    note NVARCHAR(255) NULL,
    CONSTRAINT FK_order_items_orders FOREIGN KEY (order_id) REFERENCES dbo.orders(id) ON DELETE CASCADE,
    CONSTRAINT FK_order_items_products FOREIGN KEY (product_id) REFERENCES dbo.products(id)
);
GO

-- ============================================================================
-- DU LIEU MAU (SEED DATA)
-- ============================================================================

-- 1. users (12 tai khoan: 3 tai khoan mac dinh + 9 tai khoan mau)
INSERT INTO dbo.users (fullname, username, password, role, status, status_work) VALUES
(N'Quản trị viên',     N'admin',   N'123456', N'admin',    1, 1),
(N'Nhân viên Thu ngân', N'staff',  N'123456', N'staff',    1, 1),
(N'Nhân viên Thủ kho', N'thukho',  N'123456', N'wh-staff', 1, 1),
(N'Nguyễn Văn An',     N'staff1',  N'123456', N'staff',    1, 1),
(N'Trần Thị Bình',     N'staff2',  N'123456', N'staff',    1, 1),
(N'Lê Minh Cường',     N'staff3',  N'123456', N'staff',    1, 0),
(N'Phạm Thu Dung',     N'staff4',  N'123456', N'staff',    1, 1),
(N'Hoàng Gia Huy',     N'staff5',  N'123456', N'staff',    1, 0),
(N'Vũ Thị Lan',        N'thukho1', N'123456', N'wh-staff', 1, 1),
(N'Đặng Quốc Nam',     N'thukho2', N'123456', N'wh-staff', 1, 0),
(N'Bùi Ngọc Oanh',     N'staff6',  N'123456', N'staff',    0, 0),
(N'Đỗ Thanh Phúc',     N'manager', N'123456', N'admin',    1, 1);
GO

-- 2. categories (10 danh muc)
INSERT INTO dbo.categories (name) VALUES
(N'Cà phê truyền thống'),
(N'Cà phê pha máy'),
(N'Trà trái cây'),
(N'Trà sữa'),
(N'Nước ép tươi'),
(N'Sinh tố'),
(N'Đá xay'),
(N'Bánh ngọt'),
(N'Bánh mặn'),
(N'Đồ ăn vặt');
GO

-- 3. products (15 mon)
INSERT INTO dbo.products (name, price, category_id, image_url, is_active, status) VALUES
(N'Cà phê Đen',                  25000,  1, N'', 1, 1),
(N'Cà phê Sữa',                  29000,  1, N'', 1, 1),
(N'Cà phê Muối',                 35000,  1, N'', 1, 1),
(N'Bạc Xỉu',                     32000,  1, N'', 1, 1),
(N'Espresso',                    35000,  2, N'', 1, 1),
(N'Latte Đá',                    42000,  2, N'', 1, 1),
(N'Cappuccino Nóng',             45000,  2, N'', 1, 1),
(N'Trà Đào Cam Sả',              45000,  3, N'', 1, 1),
(N'Trà Vải Nhiệt Đới',           42000,  3, N'', 1, 1),
(N'Trà Sữa Trân Châu Đường Đen', 40000,  4, N'', 1, 1),
(N'Nước Ép Cam',                 38000,  5, N'', 1, 1),
(N'Sinh Tố Bơ',                  48000,  6, N'', 1, 1),
(N'Bánh Mousse Chanh Leo',       35000,  8, N'', 1, 1),
(N'Bánh Mì Bơ Tỏi',              32000,  9, N'', 1, 1),
(N'Khoai Tây Chiên',             45000, 10, N'', 1, 1);
GO

-- 4. ingredients (15 nguyen lieu - giu nguyen id=8 la Banh mi o cho Prep_Demo_POS.sql)
INSERT INTO dbo.ingredients (name, unit, quantity, min_quantity) VALUES
(N'Hạt Cà phê',          N'g',    5000,  500),
(N'Sữa tươi',            N'ml',  10000, 1000),
(N'Sữa đặc',             N'ml',   3000,  300),
(N'Trà túi lọc (Đào)',   N'túi',   200,   30),
(N'Cam tươi',            N'quả',   100,   15),
(N'Bơ sáp',              N'g',    3000,  400),
(N'Bột mì',              N'g',    5000,  500),
(N'Bánh mì ổ',           N'ổ',      50,   10),
(N'Chocolate',           N'g',    2000,  200),
(N'Khoai tây đông lạnh', N'g',    5000,  500),
(N'Trân châu đen',       N'g',    2500,  300),
(N'Đường cát trắng',     N'g',    4000,  500),
(N'Syrup vải',           N'ml',   1500,  200),
(N'Muối hồng',           N'g',     800,  100),
(N'Chanh leo tươi',      N'quả',    60,   10);
GO

-- 5. recipes (23 dong cong thuc tru kho cho ca 15 mon)
INSERT INTO dbo.recipes (product_id, ingredient_id, quantity_required) VALUES
(1,  1,  20),
(2,  1,  20),
(2,  3,  30),
(3,  1,  20),
(3,  2,  50),
(3,  14,  2),
(4,  1,  15),
(4,  2,  80),
(4,  3,  25),
(5,  1,  18),
(6,  1,  18),
(6,  2, 150),
(7,  1,  18),
(7,  2, 140),
(8,  4,   1),
(8,  5, 0.5),
(9,  13, 30),
(10, 11, 50),
(11, 5,   2),
(12, 6, 150),
(13, 7,  50),
(14, 8,   1),
(15, 10, 200);
GO

-- 6. inventory_log (15 dong nhat ky nhap/xuat kho)
INSERT INTO dbo.inventory_log (ingredient_id, type, quantity, cost, note, created_at, user_id) VALUES
(1,  N'import', 5000, 1250000, N'Nhập hạt cà phê đầu tháng',      '2026-12-01 08:00:00', 3),
(2,  N'import', 8000,  280000, N'Nhập sữa tươi tiệt trùng',       '2026-12-01 08:15:00', 3),
(3,  N'import', 3000,  195000, N'Nhập sữa đặc có đường',          '2026-12-02 09:00:00', 9),
(4,  N'import',  200,  180000, N'Nhập trà túi lọc đào',           '2026-12-02 09:30:00', 10),
(5,  N'import',  100,  250000, N'Nhập cam tươi tại chợ đầu mối',  '2026-12-03 07:30:00', 9),
(1,  N'export',  500,       0, N'Xuất pha chế ca sáng',           '2026-12-04 07:00:00', 2),
(2,  N'export', 1200,       0, N'Xuất pha chế cuối tuần',         '2026-12-05 14:00:00', 4),
(6,  N'import', 3000,  240000, N'Nhập bơ sáp Đắk Lắk',            '2026-12-06 08:40:00', 9),
(7,  N'import', 5000,  110000, N'Nhập bột mì làm bánh',           '2026-12-07 10:00:00', 10),
(8,  N'import',   50,  150000, N'Nhập bánh mì ổ trong ngày',      '2026-12-08 06:30:00', 3),
(9,  N'import', 2000,  360000, N'Nhập chocolate nguyên chất',     '2026-12-09 11:00:00', 10),
(10, N'import', 5000,  300000, N'Nhập khoai tây đông lạnh',       '2026-12-10 13:20:00', 9),
(11, N'export',  400,       0, N'Xuất nấu trân châu ca chiều',    '2026-12-11 13:00:00', 5),
(12, N'import', 4000,   92000, N'Nhập đường cát trắng',           '2026-12-12 09:10:00', 10),
(13, N'export',  250,       0, N'Xuất quầy pha chế trà trái cây', '2026-12-15 15:00:00', 6);
GO

-- 7. vouchers (22 ma giam gia: 2 ma co ban + 20 ma mau)
INSERT INTO dbo.vouchers (code, discount_percent, description, created_at) VALUES
(N'WELCOME',     10, N'Giảm 10% cho khách hàng mới',                      '2026-10-15 08:00:00'),
(N'VIP20',       20, N'Giảm 20% cho khách hàng thân thiết',               '2026-10-20 08:00:00'),
(N'NEWMEMBER',   10, N'Giảm 10% cho thành viên mới đăng ký',              '2026-11-01 08:30:00'),
(N'COFFEE15',    15, N'Giảm 15% cho các món cà phê truyền thống',         '2026-11-03 09:15:00'),
(N'MORNING20',   20, N'Giảm 20% khung giờ sáng từ 7h đến 10h',            '2026-11-05 07:45:00'),
(N'HAPPYHOUR',   25, N'Ưu đãi giờ vàng từ 14h đến 16h',                   '2026-11-08 14:00:00'),
(N'WEEKEND10',   10, N'Giảm 10% hóa đơn cuối tuần',                       '2026-11-10 10:20:00'),
(N'STUDENT15',   15, N'Ưu đãi 15% dành cho học sinh, sinh viên',          '2026-11-12 13:10:00'),
(N'BIRTHDAY30',  30, N'Quà sinh nhật giảm 30% cho khách hàng',            '2026-11-15 11:00:00'),
(N'COMBO20',     20, N'Giảm 20% khi mua combo nước và bánh',              '2026-11-18 15:30:00'),
(N'FREESHIP',    10, N'Hỗ trợ 10% tương đương phí giao hàng',             '2026-11-20 16:45:00'),
(N'BLACKFRI',    40, N'Khuyến mãi đặc biệt ngày Black Friday',            '2026-11-27 08:00:00'),
(N'WINTER12',    12, N'Giảm 12% đồ uống nóng mùa đông',                   '2026-12-01 09:00:00'),
(N'LATTE15',     15, N'Giảm 15% khi mua Latte Đá',                        '2026-12-03 10:05:00'),
(N'TRADAOS10',   10, N'Giảm 10% cho Trà Đào Cam Sả',                      '2026-12-05 14:20:00'),
(N'BANHNGOT20',  20, N'Giảm 20% các loại bánh ngọt sau 18h',              '2026-12-08 18:15:00'),
(N'GROUP25',     25, N'Giảm 25% cho hóa đơn nhóm từ 4 người',             '2026-12-10 19:00:00'),
(N'NOEL30',      30, N'Ưu đãi mùa lễ Giáng Sinh',                         '2026-12-14 08:50:00'),
(N'YEAREND18',   18, N'Khuyến mãi tri ân khách hàng cuối năm',            '2026-12-16 12:30:00'),
(N'VIP35',       35, N'Đặc quyền giảm 35% cho khách hàng VIP',            '2026-12-18 17:10:00'),
(N'FLASH50',     50, N'Flash sale giảm sâu 50% số lượng có hạn',          '2026-12-20 11:45:00'),
(N'NEWYEAR25',   25, N'Chào năm mới 2027 giảm 25% toàn menu',             '2026-12-22 09:30:00');
GO

-- 8. work_schedules (3 ca hom nay cho staff + 15 dong lich phan ca mau)
INSERT INTO dbo.work_schedules (user_id, shift_date, shift_type) VALUES
(2, CAST(GETDATE() AS DATE), N'morning'),
(2, CAST(GETDATE() AS DATE), N'afternoon'),
(2, CAST(GETDATE() AS DATE), N'evening'),
(2, '2026-12-18', N'morning'),
(4, '2026-12-18', N'afternoon'),
(5, '2026-12-18', N'evening'),
(2, '2026-12-19', N'morning'),
(6, '2026-12-19', N'afternoon'),
(7, '2026-12-19', N'evening'),
(4, '2026-12-20', N'morning'),
(5, '2026-12-20', N'afternoon'),
(6, '2026-12-20', N'evening'),
(2, '2026-12-21', N'morning'),
(7, '2026-12-21', N'afternoon'),
(4, '2026-12-21', N'evening'),
(2, '2026-12-22', N'morning'),
(4, '2026-12-22', N'afternoon'),
(6, '2026-12-22', N'evening');
GO

-- 9. work_sessions (10 ca lich su da chot, khong de ca open ton dong gay anh huong POS)
INSERT INTO dbo.work_sessions (user_id, start_time, end_time, start_cash, end_cash, total_sales, note, status) VALUES
(2, '2026-12-18 07:00:00', '2026-12-18 12:00:00', 500000, 1250000,  750000, N'Ca sáng ổn định',         N'closed'),
(4, '2026-12-18 12:00:00', '2026-12-18 17:00:00', 500000, 1180000,  680000, N'Ca chiều khách vừa',      N'closed'),
(5, '2026-12-18 17:00:00', '2026-12-18 22:00:00', 500000, 1520000, 1020000, N'Ca tối đông khách',       N'closed'),
(2, '2026-12-19 07:00:00', '2026-12-19 12:00:00', 500000, 1340000,  840000, N'Đủ tiền két',             N'closed'),
(6, '2026-12-19 12:00:00', '2026-12-19 17:00:00', 500000, 1100000,  600000, N'Không phát sinh sự cố',   N'closed'),
(7, '2026-12-19 17:00:00', '2026-12-19 22:00:00', 500000, 1650000, 1150000, N'Doanh thu cuối tuần cao', N'closed'),
(4, '2026-12-20 07:00:00', '2026-12-20 12:00:00', 500000, 1420000,  920000, N'Bàn giao đầy đủ',         N'closed'),
(5, '2026-12-20 12:00:00', '2026-12-20 17:00:00', 500000, 1290000,  790000, N'Ổn định',                 N'closed'),
(2, '2026-12-21 07:00:00', '2026-12-21 12:00:00', 500000, 1150000,  650000, N'Đã chốt ca',              N'closed'),
(4, '2026-12-22 12:00:00', '2026-12-22 17:00:00', 500000, 1200000,  700000, N'Ca chiều đã chốt',        N'closed');
GO

-- 10. orders (15 hoa don mau)
INSERT INTO dbo.orders (user_id, order_date, total_price, payment_method, status, session_id, voucher_code, discount_percent, final_amount) VALUES
(2, '2026-12-18 07:30:00',  54000, N'cash',     N'paid',      1, NULL,          0,  54000),
(2, '2026-12-18 08:15:00',  77000, N'transfer', N'paid',      1, N'NEWMEMBER', 10,  69300),
(4, '2026-12-18 13:00:00',  90000, N'cash',     N'paid',      2, N'COFFEE15',  15,  76500),
(4, '2026-12-18 14:40:00',  83000, N'transfer', N'paid',      2, NULL,          0,  83000),
(5, '2026-12-18 18:10:00', 120000, N'transfer', N'paid',      3, N'COMBO20',   20,  96000),
(5, '2026-12-18 19:25:00',  45000, N'cash',     N'cancelled', 3, NULL,          0,  45000),
(2, '2026-12-19 08:05:00',  64000, N'cash',     N'paid',      4, N'WEEKEND10', 10,  57600),
(2, '2026-12-19 09:50:00',  87000, N'transfer', N'paid',      4, NULL,          0,  87000),
(6, '2026-12-19 15:10:00',  96000, N'cash',     N'paid',      5, N'HAPPYHOUR', 25,  72000),
(7, '2026-12-19 19:00:00', 135000, N'transfer', N'paid',      6, N'GROUP25',   25, 101250),
(4, '2026-12-20 08:45:00',  70000, N'cash',     N'paid',      7, NULL,          0,  70000),
(5, '2026-12-20 14:20:00',  80000, N'transfer', N'paid',      8, N'LATTE15',   15,  68000),
(2, '2026-12-21 09:15:00',  67000, N'cash',     N'paid',      9, N'MORNING20', 20,  53600),
(4, '2026-12-22 13:30:00',  93000, N'transfer', N'paid',     10, N'NOEL30',    30,  65100),
(4, '2026-12-22 15:00:00',  64000, N'cash',     N'paid',     10, NULL,          0,  64000);
GO

-- 11. order_items (20 dong chi tiet hoa don)
INSERT INTO dbo.order_items (order_id, product_id, quantity, note) VALUES
(1,  1, 1, N'Ít đá'),
(1,  2, 1, N'Bình thường'),
(2,  6, 1, N'Không đường'),
(2, 13, 1, N'Mang đi'),
(3,  8, 2, N'Ít ngọt'),
(4, 11, 1, N'Không đá'),
(4, 15, 1, N'Thêm tương ớt'),
(5, 10, 2, N'Trân châu mềm'),
(5, 14, 1, N'Nướng giòn'),
(6,  8, 1, N'Khách đổi ý hủy món'),
(7,  4, 2, N'Ít đá'),
(8,  7, 1, N'Nóng'),
(8,  6, 1, N'Đá riêng'),
(9, 12, 2, N'Thêm sữa đặc'),
(10, 8, 3, N'Uống tại quán'),
(11, 3, 2, N'Ít kem muối'),
(12, 6, 1, N'Bình thường'),
(12, 11, 1, N'Ít đường'),
(13, 2, 1, N'Đá ít'),
(14, 15, 2, N'Ăn tại chỗ');
GO

PRINT N'Khoi tao thanh cong co so du lieu CoffeeShopDb!';
GO
