-- ========================================
-- SQL Queries Reference - KetnoiORM
-- Các truy vấn SQL tương đương LINQ
-- ========================================

USE KetnoiORMDB;
GO

-- ===== CREATE (INSERT) =====

-- 1. Thêm một sách mới
INSERT INTO Books (Title, Author, Publisher, PublishedYear, Price, Description, PageCount, ISBN, Quantity, CreatedDate)
VALUES (
	N'Lập Trình C# Nâng Cao',      -- Title
	N'Nguyễn Văn A',                -- Author
	N'Nhà Xuất Bản Đại Học',        -- Publisher
	2023,                           -- PublishedYear
	250000,                         -- Price
	N'Học lập trình C# từ cơ bản đến nâng cao',  -- Description
	450,                            -- PageCount
	'978-1234567890',               -- ISBN
	10,                             -- Quantity
	GETUTCDATE()                    -- CreatedDate
);

-- 2. Lấy ID vừa insert
SELECT SCOPE_IDENTITY() AS NewBookId;

-- ===== READ (SELECT) =====

-- 3. Lấy tất cả sách (tương đương GetAllBooksAsync)
SELECT 
	BookId, Title, Author, Publisher, PublishedYear, 
	Price, Description, PageCount, ISBN, Quantity, CreatedDate
FROM Books
ORDER BY CreatedDate DESC;

-- 4. Lấy sách theo ID (tương đương GetBookByIdAsync)
SELECT * FROM Books WHERE BookId = 1;

-- 5. Lấy sách theo tác giả (tương đương GetBooksByAuthorAsync)
SELECT * FROM Books WHERE Author = N'Nguyễn Văn A';

-- 6. Lấy sách theo nhà xuất bản (tương đương GetBooksByPublisherAsync)
SELECT * FROM Books WHERE Publisher = N'Nhà Xuất Bản Đại Học';

-- 7. Lấy sách theo năm xuất bản (tương đương GetBooksByYearAsync)
SELECT * FROM Books WHERE PublishedYear = 2023;

-- 8. Tìm kiếm sách theo từ khóa (tương đương SearchBooksAsync)
SELECT * FROM Books 
WHERE Title LIKE N'%C#%' OR Author LIKE N'%C#%'
ORDER BY CreatedDate DESC;

-- 9. Lấy sách theo giá (tương đương GetBooksOrderedByPriceAsync)
SELECT * FROM Books ORDER BY Price ASC;
SELECT * FROM Books ORDER BY Price DESC;

-- 10. Lấy sách có giá cao nhất
SELECT TOP 1 * FROM Books ORDER BY Price DESC;

-- 11. Lấy sách có giá thấp nhất
SELECT TOP 1 * FROM Books ORDER BY Price ASC;

-- 12. Lấy sách có số lượng > 0 (sách còn hàng)
SELECT * FROM Books WHERE Quantity > 0;

-- 13. Lấy sách hết hàng
SELECT * FROM Books WHERE Quantity <= 0;

-- 14. Lấy sách của 1 tác giả, sắp xếp theo giá
SELECT * FROM Books 
WHERE Author = N'Nguyễn Văn A'
ORDER BY Price DESC;

-- 15. Lấy N sách mới nhất
SELECT TOP 5 * FROM Books ORDER BY CreatedDate DESC;

-- 16. Đếm tất cả sách (tương đương GetTotalBooksCountAsync)
SELECT COUNT(*) AS TotalBooks FROM Books;

-- 17. Đếm sách của một tác giả
SELECT COUNT(*) AS BookCount FROM Books WHERE Author = N'Nguyễn Văn A';

-- 18. Lấy sách theo khoảng giá
SELECT * FROM Books WHERE Price BETWEEN 100000 AND 300000;

-- 19. Lấy tổng giá trị tất cả sách
SELECT SUM(Price * Quantity) AS TotalValue FROM Books;

-- 20. Lấy giá trung bình sách
SELECT AVG(Price) AS AveragePrice FROM Books;

-- ===== UPDATE =====

-- 21. Cập nhật thông tin sách (tương đương UpdateBookAsync)
UPDATE Books
SET 
	Title = N'Lập Trình C# Pro',
	Author = N'Nguyễn Văn B',
	Price = 280000,
	Quantity = 20
WHERE BookId = 1;

-- 22. Cập nhật giá sách
UPDATE Books SET Price = Price * 1.1 WHERE BookId = 1;  -- Tăng 10%

-- 23. Cập nhật số lượng
UPDATE Books SET Quantity = Quantity - 5 WHERE BookId = 1;  -- Giảm 5 cái

-- 24. Cập nhật hàng loạt - tất cả sách của 1 tác giả
UPDATE Books 
SET Price = Price * 1.1 
WHERE Author = N'Nguyễn Văn A';

-- ===== DELETE =====

-- 25. Xóa sách theo ID (tương đương DeleteBookAsync)
DELETE FROM Books WHERE BookId = 1;

-- 26. Xóa tất cả sách hết hàng
DELETE FROM Books WHERE Quantity <= 0;

-- 27. Xóa sách trước một ngày cụ thể
DELETE FROM Books WHERE CreatedDate < '2026-01-01';

-- ===== ADVANCED QUERIES =====

-- 28. Thống kê sách theo nhà xuất bản
SELECT 
	Publisher,
	COUNT(*) AS BookCount,
	AVG(Price) AS AvgPrice,
	MIN(Price) AS MinPrice,
	MAX(Price) AS MaxPrice
FROM Books
GROUP BY Publisher
ORDER BY BookCount DESC;

-- 29. Thống kê sách theo năm
SELECT 
	PublishedYear,
	COUNT(*) AS BookCount,
	AVG(Price) AS AvgPrice
FROM Books
GROUP BY PublishedYear
ORDER BY PublishedYear DESC;

-- 30. Tác giả có sách nhiều nhất
SELECT TOP 1
	Author,
	COUNT(*) AS BookCount
FROM Books
GROUP BY Author
ORDER BY BookCount DESC;

-- 31. Sách tạo gần đây nhất (trong 7 ngày)
SELECT * FROM Books 
WHERE CreatedDate >= DATEADD(DAY, -7, GETUTCDATE())
ORDER BY CreatedDate DESC;

-- 32. Lấy sách hết hàng lâu nhất
SELECT TOP 10 * FROM Books 
WHERE Quantity = 0
ORDER BY CreatedDate ASC;

-- 33. Tìm kiếm sách - phân trang (Limit & Offset)
-- Trang 1 (10 items mỗi trang)
SELECT * FROM Books 
ORDER BY CreatedDate DESC
OFFSET 0 ROWS FETCH NEXT 10 ROWS ONLY;

-- Trang 2
SELECT * FROM Books 
ORDER BY CreatedDate DESC
OFFSET 10 ROWS FETCH NEXT 10 ROWS ONLY;

-- 34. Tìm kiếm kết hợp nhiều điều kiện
SELECT * FROM Books
WHERE 
	(Title LIKE N'%C#%' OR Author LIKE N'%Nguyễn%')
	AND Price BETWEEN 100000 AND 500000
	AND PublishedYear >= 2022
	AND Quantity > 0
ORDER BY Price DESC;

-- ===== TRANSACTION EXAMPLE =====

-- 35. Transaction - Thêm sách + log
BEGIN TRANSACTION;
BEGIN TRY
	INSERT INTO Books (Title, Author, Publisher, PublishedYear, Price, Quantity)
	VALUES (N'Sách Mới', N'Tác Giả Mới', N'NXB Mới', 2024, 150000, 5);

	-- In ra ID mới
	DECLARE @NewId INT = SCOPE_IDENTITY();
	PRINT 'Sách mới được tạo với ID: ' + CAST(@NewId AS NVARCHAR(10));

	COMMIT TRANSACTION;
END TRY
BEGIN CATCH
	ROLLBACK TRANSACTION;
	PRINT 'Lỗi: ' + ERROR_MESSAGE();
END CATCH;

-- ===== INDEX QUERIES =====

-- 36. Xem tất cả indexes
SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID('Books');

-- 37. Tạo index mới (nếu chưa có)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Books_Price')
BEGIN
	CREATE INDEX IX_Books_Price ON Books(Price);
END;

-- ===== TABLE STATISTICS =====

-- 38. Xem thông tin bảng
SELECT 
	'Books' AS TableName,
	COUNT(*) AS RowCount,
	DATALENGTH(Title) / 1024 / 1024 AS SizeMB
FROM Books;

-- 39. Xem tất cả columns của bảng Books
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Books'
ORDER BY ORDINAL_POSITION;

-- ===== RESET DATA =====

-- 40. Xóa tất cả sách (cảnh báo: không khôi phục được!)
DELETE FROM Books;

-- 41. Reset IDENTITY (Auto-increment) về 0
DBCC CHECKIDENT ('Books', RESEED, 0);

-- 42. Xem IDENTITY hiện tại
DBCC CHECKIDENT ('Books');

-- ===== BACKUP DATA =====

-- 43. Backup bảng vào bảng mới
SELECT * INTO Books_Backup FROM Books;

-- 44. Restore từ backup
TRUNCATE TABLE Books;
INSERT INTO Books SELECT * FROM Books_Backup;

-- ===== COMMON ERRORS TROUBLESHOOTING =====

-- 45. Tìm sách trùng tên
SELECT Title, COUNT(*) AS DuplicateCount
FROM Books
GROUP BY Title
HAVING COUNT(*) > 1;

-- 46. Tìm NULL values
SELECT * FROM Books WHERE Title IS NULL OR Author IS NULL;

-- 47. Tìm sách có ISBN trùng
SELECT ISBN, COUNT(*) AS Count
FROM Books
WHERE ISBN IS NOT NULL
GROUP BY ISBN
HAVING COUNT(*) > 1;

-- ========================================
-- Ghi chú:
-- - Thay "User" bằng tên user SQL Server của bạn
-- - Thay "password" bằng mật khẩu thực tế
-- - Tất cả SQL này chạy trên SQL Server 2019+
-- ========================================
