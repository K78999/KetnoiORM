# Dự Án Quản Lý Sách - KetnoiORM

## 📋 Mô Tả
Dự án này thực hiện chức năng **CRUD (Create, Read, Update, Delete)** để quản lý thông tin sách sử dụng **ASP.NET Core MVC** và **Entity Framework Core** (ORM - Object Relational-Mapping).

## 🛠️ Công Nghệ Sử Dụng
- **Framework**: ASP.NET Core 10.0
- **ORM**: Entity Framework Core 10.0
- **Database**: SQL Server
- **UI Framework**: Bootstrap 5

## 📁 Cấu Trúc Dự Án

```
KetnoiORM/
├── Models/
│   ├── Book.cs              # Model sách
│   └── ErrorViewModel.cs    # Model lỗi
├── Data/
│   └── BookDbContext.cs    # DbContext (ORM)
├── Repositories/
│   ├── IBookRepository.cs  # Interface Repository
│   └── BookRepository.cs   # Repository (CRUD operations)
├── Controllers/
│   └── BooksController.cs  # Controller xử lý request
├── Views/Books/
│   ├── Index.cshtml        # Danh sách sách
│   ├── Create.cshtml       # Form tạo sách
│   ├── Edit.cshtml         # Form chỉnh sửa sách
│   ├── Delete.cshtml       # Xác nhận xóa sách
│   └── Details.cshtml      # Chi tiết sách
├── Database/
│   └── CreateDatabase.sql   # SQL script tạo database
├── Program.cs              # Cấu hình DI (Dependency Injection)
├── appsettings.json        # Connection string
└── KetnoiORM.csproj        # Project file

```

## 🚀 Hướng Dẫn Cài Đặt

### 1️⃣ Yêu Cầu Tiên Quyết
- Visual Studio 2022 hoặc mới hơn
- .NET 10.0 SDK
- SQL Server 2019 hoặc mới hơn

### 2️⃣ Các Bước Cài Đặt

#### Bước 1: Tạo Database
1. Mở **SQL Server Management Studio (SSMS)**
2. Mở file `KetnoiORM/Database/CreateDatabase.sql`
3. Chạy script để tạo database và bảng `Books`

#### Bước 2: Cập Nhật Connection String
- Mở `appsettings.json`
- Cập nhật connection string nếu cần (mặc định: `Server=.;Database=KetnoiORMDB;`)

#### Bước 3: Cài Đặt Dependencies
```bash
cd KetnoiORM
dotnet restore
```

#### Bước 4: Chạy Ứng Dụng
```bash
dotnet run
```

Hoặc bấm **F5** trong Visual Studio

#### Bước 5: Truy Cập Ứng Dụng
- Mở trình duyệt: http://localhost:5000/Books (hoặc port được hiển thị)

## 📖 Các Chức Năng CRUD

### ✅ CREATE (Tạo)
- **Endpoint**: `/Books/Create` (GET/POST)
- **Chức năng**: Tạo sách mới
- **Repository**: `BookRepository.AddBookAsync()`

### ✅ READ (Đọc)
- **Endpoint**: `/Books/Index` (GET)
- **Chức năng**: Hiển thị danh sách sách, tìm kiếm
- **Repository**: 
  - `GetAllBooksAsync()` - Lấy tất cả
  - `GetBookByIdAsync()` - Lấy theo ID
  - `SearchBooksAsync()` - Tìm kiếm

### ✅ UPDATE (Cập Nhật)
- **Endpoint**: `/Books/Edit` (GET/POST)
- **Chức năng**: Chỉnh sửa thông tin sách
- **Repository**: `UpdateBookAsync()`

### ✅ DELETE (Xóa)
- **Endpoint**: `/Books/Delete` (GET/POST)
- **Chức năng**: Xóa sách
- **Repository**: `DeleteBookAsync()`

## 🏗️ Kiến Trúc ORM (Object Relational-Mapping)

### Entity Framework Core - DbContext
```csharp
public class BookDbContext : DbContext
{
	public DbSet<Book> Books { get; set; }
}
```

### Model (C# Object)
```csharp
public class Book
{
	public int BookId { get; set; }
	public string? Title { get; set; }
	// ... other properties
}
```

### Repository Pattern
```csharp
public class BookRepository : IBookRepository
{
	// CRUD operations using ORM
	public async Task<List<Book>> GetAllBooksAsync()
	{
		return await _context.Books.ToListAsync();
	}
}
```

## 📊 Entity Relationship

```
Book Table Schema:
┌─────────────────────────────────────┐
│ Books                               │
├─────────────────────────────────────┤
│ BookId (PK)           INTEGER       │
│ Title                 NVARCHAR(200) │
│ Author                NVARCHAR(100) │
│ Publisher             NVARCHAR(100) │
│ PublishedYear         INTEGER       │
│ Price                 DECIMAL(18,2) │
│ Description           NVARCHAR(500) │
│ PageCount             INTEGER       │
│ ISBN                  NVARCHAR(20)  │
│ Quantity              INTEGER       │
│ CreatedDate           DATETIME      │
└─────────────────────────────────────┘
```

## 🔍 Các Phương Thức Repository Chính

| Method | Mô Tả | Loại |
|--------|-------|------|
| `GetAllBooksAsync()` | Lấy tất cả sách | SELECT |
| `GetBookByIdAsync(id)` | Lấy sách theo ID | SELECT |
| `AddBookAsync(book)` | Thêm sách mới | INSERT |
| `UpdateBookAsync(book)` | Cập nhật sách | UPDATE |
| `DeleteBookAsync(id)` | Xóa sách | DELETE |
| `SearchBooksAsync(keyword)` | Tìm kiếm sách | SELECT |
| `GetBooksByPublisherAsync(publisher)` | Lấy sách theo NXB | SELECT |
| `GetBooksByYearAsync(year)` | Lấy sách theo năm | SELECT |
| `GetBooksOrderedByPriceAsync()` | Sắp xếp theo giá | SELECT |
| `BookExistsAsync(id)` | Kiểm tra sự tồn tại | SELECT |
| `GetTotalBooksCountAsync()` | Đếm tổng số sách | COUNT |

## 🎯 Ưu Điểm Của ORM

1. **Giảm SQL Code**: Không cần viết SQL trực tiếp
2. **An Toàn**: Tránh SQL Injection
3. **Bảo Trì Dễ**: Code C# dễ đọc hơn SQL
4. **Hỗ Trợ Portability**: Chuyển DB dễ dàng
5. **Strongly Typed**: Kiểm tra lỗi tại compile time

## 📝 Validation Rules

- **Title**: Bắt buộc, tối đa 200 ký tự
- **Author**: Bắt buộc, tối đa 100 ký tự
- **Publisher**: Bắt buộc, tối đa 100 ký tự
- **PublishedYear**: Bắt buộc
- **Price**: Bắt buộc, phải > 0
- **Quantity**: Mặc định 0
- **ISBN**: Tối đa 20 ký tự

## 🐛 Xử Lý Lỗi

- Try-catch blocks trong Repository
- Custom exception messages
- Logging errors
- User-friendly error messages

## 📚 Tài Liệu Tham Khảo

- [Entity Framework Core Docs](https://docs.microsoft.com/en-us/ef/core/)
- [ASP.NET Core Docs](https://docs.microsoft.com/en-us/aspnet/core/)
- [SQL Server Docs](https://docs.microsoft.com/en-us/sql/sql-server/)

## 🤝 Tác Giả

**Sinh viên**: [Nhập tên sinh viên]
**Lớp**: [Nhập lớp]
**Ngày Tạo**: `2026-06-15`

---

**Lưu ý**: Đây là dự án học tập, vui lòng cập nhật thông tin sinh viên trước khi nộp.
