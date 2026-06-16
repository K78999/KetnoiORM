# 🏗️ Repository Pattern & ORM trong Dự Án KetnoiORM

## 📌 Khái Niệm Repository Pattern

**Repository Pattern** là một design pattern giúp **tách biệt logic truy vấn database** khỏi business logic. 

```
┌─────────────────────────────────────────────┐
│         Controller / Business Logic         │
└──────────────────────┬──────────────────────┘
					   │
					   ▼
┌─────────────────────────────────────────────┐
│        IRepository Interface                │
│   Định nghĩa các method CRUD               │
└──────────────────────┬──────────────────────┘
					   │
					   ▼
┌─────────────────────────────────────────────┐
│      Concrete Repository Implementation    │
│   Thực hiện các method CRUD                │
└──────────────────────┬──────────────────────┘
					   │
					   ▼
┌─────────────────────────────────────────────┐
│      DbContext (Entity Framework Core)     │
└──────────────────────┬──────────────────────┘
					   │
					   ▼
┌─────────────────────────────────────────────┐
│           SQL Server Database              │
└─────────────────────────────────────────────┘
```

---

## 🎯 Ưu Điểm của Repository Pattern

1. **Separation of Concerns** - Tách biệt trách nhiệm
2. **Reusability** - Tái sử dụng code
3. **Testability** - Dễ viết Unit Test (Mock repository)
4. **Maintainability** - Dễ bảo trì
5. **Database Agnostic** - Dễ chuyển DB (SQL Server → PostgreSQL)

---

## 🔑 Các Thành Phần Chính

### 1️⃣ Interface IBookRepository

**File: `Repositories/IBookRepository.cs`**

Định nghĩa các method CRUD mà Repository phải implement.

```csharp
public interface IBookRepository
{
	// CREATE
	Task<Book> AddBookAsync(Book book);

	// READ
	Task<List<Book>> GetAllBooksAsync();
	Task<Book?> GetBookByIdAsync(int id);
	Task<List<Book>> SearchBooksAsync(string keyword);

	// UPDATE
	Task<Book> UpdateBookAsync(Book book);

	// DELETE
	Task<bool> DeleteBookAsync(int id);
}
```

### 2️⃣ Repository Implementation

**File: `Repositories/BookRepository.cs`**

Implement interface và thực hiện các truy vấn database.

```csharp
public class BookRepository : IBookRepository
{
	private readonly BookDbContext _context;

	public BookRepository(BookDbContext context)
	{
		_context = context;
	}

	// CREATE - Thêm sách mới
	public async Task<Book> AddBookAsync(Book book)
	{
		_context.Books.Add(book);
		await _context.SaveChangesAsync();
		return book;
	}

	// READ - Lấy tất cả sách
	public async Task<List<Book>> GetAllBooksAsync()
	{
		return await _context.Books
			.OrderByDescending(b => b.CreatedDate)
			.ToListAsync();
	}

	// UPDATE - Cập nhật sách
	public async Task<Book> UpdateBookAsync(Book book)
	{
		_context.Books.Update(book);
		await _context.SaveChangesAsync();
		return book;
	}

	// DELETE - Xóa sách
	public async Task<bool> DeleteBookAsync(int id)
	{
		var book = await _context.Books.FindAsync(id);
		if (book != null)
		{
			_context.Books.Remove(book);
			await _context.SaveChangesAsync();
			return true;
		}
		return false;
	}
}
```

### 3️⃣ DbContext (Entity Framework Core)

**File: `Data/BookDbContext.cs`**

Đại diện cho session với database, quản lý entities.

```csharp
public class BookDbContext : DbContext
{
	public BookDbContext(DbContextOptions<BookDbContext> options) 
		: base(options) { }

	public DbSet<Book> Books { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.Entity<Book>(entity =>
		{
			entity.HasKey(e => e.BookId);
			entity.Property(e => e.Title).IsRequired();
			// ... more configurations
		});
	}
}
```

### 4️⃣ Model (C# Object)

**File: `Models/Book.cs`**

Đại diện cho một dòng trong bảng Books.

```csharp
public class Book
{
	public int BookId { get; set; }
	public string? Title { get; set; }
	public string? Author { get; set; }
	public string? Publisher { get; set; }
	public int PublishedYear { get; set; }
	public decimal Price { get; set; }
	public int Quantity { get; set; }
	public DateTime CreatedDate { get; set; }
}
```

---

## 🔄 Luồng Xử Lý CRUD

### CREATE - Thêm Sách Mới

```
1. User điền form Create → submit
   ↓
2. BooksController.Create(POST) nhận request
   ↓
3. Validate ModelState
   ↓
4. Gọi _bookRepository.AddBookAsync(book)
   ↓
5. Repository:
   - _context.Books.Add(book)
   - _context.SaveChangesAsync()
   ↓
6. DbContext tạo SQL INSERT:
   INSERT INTO Books (Title, Author, ...) VALUES (...)
   ↓
7. SQL Server thực hiện INSERT
   ↓
8. Repository return object với ID mới
   ↓
9. Controller hiển thị success message
```

### READ - Đọc Sách

```
1. User truy cập /Books/Index
   ↓
2. BooksController.Index() nhận GET request
   ↓
3. Gọi _bookRepository.GetAllBooksAsync()
   ↓
4. Repository:
   return await _context.Books
	   .OrderByDescending(b => b.CreatedDate)
	   .ToListAsync();
   ↓
5. DbContext tạo SQL SELECT:
   SELECT BookId, Title, Author, ... FROM Books
   ORDER BY CreatedDate DESC
   ↓
6. SQL Server trả về List<Book>
   ↓
7. Controller pass data vào View
   ↓
8. View hiển thị bảng sách
```

### UPDATE - Cập Nhật Sách

```
1. User click nút Edit → điền form → submit
   ↓
2. BooksController.Edit(POST) nhận request
   ↓
3. Validate ModelState
   ↓
4. Gọi _bookRepository.UpdateBookAsync(book)
   ↓
5. Repository:
   - _context.Books.Update(book)
   - _context.SaveChangesAsync()
   ↓
6. DbContext tạo SQL UPDATE:
   UPDATE Books SET Title=..., Author=... WHERE BookId=...
   ↓
7. SQL Server thực hiện UPDATE
   ↓
8. Controller redirect về Index
```

### DELETE - Xóa Sách

```
1. User click nút Delete → Confirm → Xác nhận
   ↓
2. BooksController.DeleteConfirmed(POST) nhận request
   ↓
3. Gọi _bookRepository.DeleteBookAsync(id)
   ↓
4. Repository:
   - _context.Books.Remove(book)
   - _context.SaveChangesAsync()
   ↓
5. DbContext tạo SQL DELETE:
   DELETE FROM Books WHERE BookId=...
   ↓
6. SQL Server thực hiện DELETE
   ↓
7. Controller redirect về Index
```

---

## 🔍 ORM vs Raw SQL

### ❌ Cách Cũ - Raw SQL

```csharp
// Phải viết SQL trực tiếp - dễ lỗi
string query = "SELECT * FROM Books WHERE Author = '" + author + "'";
// ⚠️ SQL Injection vulnerability!

var connection = new SqlConnection(_connectionString);
var command = new SqlCommand(query, connection);
var result = command.ExecuteReader();

// Phải mapping từng cột
while (result.Read())
{
	var book = new Book
	{
		BookId = (int)result["BookId"],
		Title = (string)result["Title"],
		Author = (string)result["Author"],
		// ... mapping tất cả columns
	};
}
```

### ✅ Cách Mới - ORM (Entity Framework Core)

```csharp
// LINQ - An toàn, dễ đọc
var books = await _context.Books
	.Where(b => b.Author == author)  // Tự động parameterized
	.ToListAsync();                   // Auto-mapping đến List<Book>

// 🎯 ORM tự động:
// 1. Sinh SQL query
// 2. Thực hiện trên DB
// 3. Mapping kết quả về objects
// 4. Bảo vệ chống SQL Injection
```

---

## 📊 Dependency Injection (DI)

Trong `Program.cs`, ta đăng ký Repository:

```csharp
// Đăng ký DbContext
builder.Services.AddDbContext<BookDbContext>(options =>
	options.UseSqlServer(connectionString));

// Đăng ký Repository
builder.Services.AddScoped<IBookRepository, BookRepository>();
```

### Cách Hoạt Động:

```csharp
// Controller yêu cầu dependency
public class BooksController : Controller
{
	private readonly IBookRepository _bookRepository;

	// Constructor Injection - ASP.NET Core tự inject
	public BooksController(IBookRepository bookRepository)
	{
		_bookRepository = bookRepository;  // ← Automatic injection
	}
}
```

**DI Container sẽ:**
1. Nhận thấy BooksController cần IBookRepository
2. Tìm đến BookRepository implementation
3. Tạo instance của BookRepository
4. Inject vào constructor BooksController

---

## 🧪 Async/Await Pattern

Tất cả các method trong Repository sử dụng `async/await`:

```csharp
// Async method - không block thread
public async Task<List<Book>> GetAllBooksAsync()
{
	return await _context.Books.ToListAsync();
	//     ↑ Chờ kết quả mà không block thread
}

// Cách gọi
var books = await _bookRepository.GetAllBooksAsync();
//           ↑ Chờ kết quả trong method async
```

**Lợi ích:**
- ⚡ Hiệu suất cao - thread pool có thế handle nhiều request
- 🔁 Non-blocking I/O - ưa tiên cho web applications
- 🎯 Scalability - có thể xử lý hàng ngàn request cùng lúc

---

## 🎨 LINQ (Language Integrated Query)

Dùng C# để query data thay vì SQL:

```csharp
// SELECT * FROM Books WHERE Title LIKE '%keyword%' 
var results = _context.Books
	.Where(b => b.Title.Contains(keyword))
	.ToList();

// SELECT * FROM Books ORDER BY Price DESC
var sorted = _context.Books
	.OrderByDescending(b => b.Price)
	.ToList();

// SELECT COUNT(*) FROM Books
var count = await _context.Books.CountAsync();

// SELECT * FROM Books WHERE Author = 'X' AND Price > 100
var filtered = _context.Books
	.Where(b => b.Author == "X" && b.Price > 100)
	.ToListAsync();
```

---

## ✅ Best Practices

1. **Luôn sử dụng Async**: `GetAllBooksAsync()` thay vì `GetAllBooks()`
2. **Error Handling**: Try-catch trong Repository
3. **Validation**: Validate trong model & controller
4. **Logging**: Ghi log lỗi cho debugging
5. **Connection Management**: Để EF Core quản lý connections
6. **Parameterization**: LINQ tự động parameterize queries

---

## 📚 Tài Liệu Tham Khảo

- [Entity Framework Core Documentation](https://docs.microsoft.com/en-us/ef/core/)
- [Repository Pattern](https://martinfowler.com/eaaCatalog/repository.html)
- [LINQ](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/linq/)
- [Async/Await](https://docs.microsoft.com/en-us/archive/msdn-magazine/2013/march/async-await-best-practices-in-asynchronous-programming)
- [Dependency Injection](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection)

---

**Tóm lại**: Repository Pattern + ORM giúp viết code sạch, an toàn, dễ bảo trì! 🚀
