-- ========================================
-- SQL Script: Tạo Database KetnoiORMDB
-- Dụng cụ: SQL Server
-- ========================================

-- 1. Kiểm tra và tạo Database
IF NOT EXISTS (SELECT 1 FROM sys.databases WHERE name = 'KetnoiORMDB')
BEGIN
	CREATE DATABASE KetnoiORMDB;
END
GO

-- 2. Sử dụng Database
USE KetnoiORMDB;
GO

-- 3. Tạo bảng Book (nếu chưa tồn tại)
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Books')
BEGIN
	CREATE TABLE Books (
		BookId INT PRIMARY KEY IDENTITY(1,1),
		Title NVARCHAR(200) NOT NULL,
		Author NVARCHAR(100) NOT NULL,
		Publisher NVARCHAR(100) NOT NULL,
		PublishedYear INT NOT NULL,
		Price DECIMAL(18, 2) NOT NULL,
		Description NVARCHAR(500),
		PageCount INT,
		ISBN NVARCHAR(20),
		Quantity INT DEFAULT 0,
		CreatedDate DATETIME DEFAULT GETUTCDATE()
	);

	-- Thêm chỉ mục
	CREATE INDEX IX_Books_Title ON Books(Title);
	CREATE INDEX IX_Books_Author ON Books(Author);
	CREATE INDEX IX_Books_Publisher ON Books(Publisher);
	CREATE INDEX IX_Books_CreatedDate ON Books(CreatedDate);

	PRINT 'Bảng Books đã được tạo thành công!';
END
ELSE
BEGIN
	PRINT 'Bảng Books đã tồn tại!';
END
GO

-- 4. Dữ liệu mẫu (tùy chọn)
-- Chỉ chèn nếu bảng trống
IF NOT EXISTS (SELECT 1 FROM Books)
BEGIN
	INSERT INTO Books (Title, Author, Publisher, PublishedYear, Price, Description, PageCount, ISBN, Quantity)
	VALUES
		(N'Lập Trình C# Nâng Cao', N'Nguyễn Văn A', N'Nhà Xuất Bản Đại Học', 2023, 250000, N'Học lập trình C# từ cơ bản đến nâng cao', 450, '978-1234567890', 10),
		(N'Thiết Kế Web Hiện Đại', N'Trần Thị B', N'NXB Khoa Học & Kỹ Thuật', 2023, 180000, N'Thiết kế web responsive với HTML5, CSS3, JavaScript', 380, '978-0987654321', 8),
		(N'Entity Framework Core', N'Phạm Văn C', N'NXB Công Nghệ', 2022, 280000, N'Hướng dẫn chi tiết về ORM với Entity Framework Core', 520, '978-5555555555', 5),
		(N'ASP.NET Core Practice', N'Võ Văn D', N'NXB Bách Khoa', 2023, 320000, N'Thực hành xây dựng ứng dụng ASP.NET Core', 600, '978-6666666666', 12),
		(N'SQL Server Database', N'Lê Thị E', N'NXB Lập Trình Viên', 2021, 220000, N'Quản lý và tối ưu hóa cơ sở dữ liệu SQL Server', 420, '978-7777777777', 7);

	PRINT N'Đã chèn 5 dòng dữ liệu mẫu!';
END
GO

-- 5. Hiển thị thông tin bảng
SELECT 
	N'Danh Sách Sách Hiện Có' AS 'Thông Tin',
	COUNT(*) AS 'Tổng Số Sách'
FROM Books;

SELECT 
	BookId AS 'ID',
	Title AS 'Tên Sách',
	Author AS 'Tác Giả',
	Publisher AS 'Nhà Xuất Bản',
	PublishedYear AS 'Năm',
	Price AS 'Giá',
	Quantity AS 'Số Lượng',
	CreatedDate AS 'Ngày Tạo'
FROM Books
ORDER BY CreatedDate DESC;
GO
