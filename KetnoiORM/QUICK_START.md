# 🚀 Hướng Dẫn Chạy Dự Án KetnoiORM

## ⏱️ Tóm Tắt Nhanh (Quick Start)

1. **Tạo Database**: Chạy file `KetnoiORM/Database/CreateDatabase.sql` trong SQL Server Management Studio
2. **Cập nhật Connection String**: Kiểm tra `appsettings.json` (nếu cần)
3. **Chạy ứng dụng**: F5 hoặc `dotnet run`
4. **Truy cập**: http://localhost:5000/Books

---

## 📍 Bước 1: Tạo Database SQL Server

### Cách 1: Dùng SQL Server Management Studio (Khuyên Dùng)

1. Mở **SQL Server Management Studio**
2. Kết nối đến SQL Server (mặc định: `.`)
3. **Chuột phải** → **New Query**
4. **Copy & Paste** nội dung từ file: `KetnoiORM/Database/CreateDatabase.sql`
5. Bấm **Execute** (hoặc **F5**)

```
Output mong muốn:
- Bảng Books đã được tạo thành công!
- Đã chèn 5 dòng dữ liệu mẫu!
- Danh Sách Sách Hiện Có | Tổng Số Sách: 5
```

### Cách 2: Dùng PowerShell (Nếu có sqlcmd)

```powershell
sqlcmd -S . -d master -i "KetnoiORM\Database\CreateDatabase.sql"
```

---

## 📍 Bước 2: Cập Nhật Connection String (Tùy Chọn)

**Nếu SQL Server của bạn khác `localhost` hoặc có authentication, cập nhật:**

File: `KetnoiORM/appsettings.json`

```json
{
  "ConnectionStrings": {
	"DefaultConnection": "Server=YOUR_SERVER_NAME;Database=KetnoiORMDB;Trusted_Connection=true;TrustServerCertificate=true;"
  }
}
```

**Ví dụ phổ biến:**

| Trường Hợp | Connection String |
|-----------|-------------------|
| Localhost (Default) | `Server=.;Database=KetnoiORMDB;Trusted_Connection=true;TrustServerCertificate=true;` |
| Named Instance | `Server=COMPUTERNAME\SQLEXPRESS;Database=KetnoiORMDB;Trusted_Connection=true;` |
| Azure SQL | `Server=tcp:server.database.windows.net,1433;Initial Catalog=KetnoiORMDB;Persist Security Info=False;User ID=username;Password=password;` |

---

## 📍 Bước 3: Mở & Chạy Project

### Cách 1: Visual Studio (Khuyên Dùng)

1. Mở `KetnoiORM.slnx` với Visual Studio
2. Chờ Intellisense tải xong
3. Bấm **Ctrl + Shift + B** → Build Solution
4. Bấm **F5** → Start Debugging

ℹ️ Ứng dụng sẽ tự động mở http://localhost:5000 (hoặc port khác)

### Cách 2: Command Line

```powershell
cd E:\Congngheweb\KetnoiORM\KetnoiORM

# Build project
dotnet build

# Run project
dotnet run

# Output:
# info: Microsoft.Hosting.Lifetime[14]
#       Now listening on: https://localhost:5015
```

---

## 📍 Bước 4: Truy Cập Giao Diện Web

**Mở trình duyệt web:**

1. **Danh Sách Sách**: http://localhost:5000/Books
   - Xem tất cả sách
   - Tìm kiếm sách

2. **Tạo Sách**: http://localhost:5000/Books/Create
   - Form để thêm sách mới

3. **Chi Tiết Sách**: http://localhost:5000/Books/Details/1
   - Xem chi tiết sách ID=1

4. **Sửa Sách**: http://localhost:5000/Books/Edit/1
   - Form chỉnh sửa sách ID=1

5. **Xóa Sách**: http://localhost:5000/Books/Delete/1
   - Xác nhận xóa sách ID=1

---

## 🧪 Test Các Chức Năng CRUD

### 1️⃣ CREATE - Tạo Sách Mới

```
URL: http://localhost:5000/Books/Create (POST)

Thông tin nhập:
- Tên Sách: "Lập Trình .NET Advanced"
- Tác Giả: "Nguyễn Văn A"
- Nhà Xuất Bản: "NXB Kỹ Thuật"
- Năm Xuất Bản: 2024
- Giá: 350000
- Số Lượng: 15
- Số Trang: 650
- ISBN: 978-1234567890
- Mô Tả: "Hướng dẫn chi tiết lập trình .NET Core"

Kết Quả: ✅ Sách được tạo thành công!
```

### 2️⃣ READ - Xem Danh Sách

```
URL: http://localhost:5000/Books/Index (GET)

Thiên Năng:
- Hiển thị danh sách tất cả sách
- Nút tìm kiếm theo tên hoặc tác giả
- Nút View (chi tiết), Edit (sửa), Delete (xóa)

Kết Quả: ✅ Danh sách sách được hiển thị
```

### 3️⃣ UPDATE - Cập Nhật Sách

```
URL: http://localhost:5000/Books/Edit/1 (GET/POST)

Cách làm:
1. Click nút "Sửa" trên danh sách
2. Thay đổi thông tin (vd: giá)
3. Click "Lưu Thay Đổi"

Kết Quả: ✅ Sách được cập nhật thành công!
```

### 4️⃣ DELETE - Xóa Sách

```
URL: http://localhost:5000/Books/Delete/1 (GET/POST)

Cách làm:
1. Click nút "Xóa" trên danh sách
2. Kiểm tra thông tin sách
3. Click "Xóa Sách" để xác nhận

Kết Quả: ✅ Sách được xóa thành công!
```

---

## 🔧 Xử Lý Sự Cố Thường Gặp

### ❌ Vấn Đề: "Cannot connect to SQL Server"

**Giải Pháp:**
1. Kiểm tra SQL Server đang chạy: Services → SQL Server (MSSQLSERVER)
2. Kiểm tra connection string trong `appsettings.json`
3. Thử `Server=(localdb)\mssqllocaldb` nếu dùng Local DB

### ❌ Vấn Đề: "Database does not exist"

**Giải Pháp:**
1. Chạy lại script `CreateDatabase.sql`
2. Kiểm tra tên database là `KetnoiORMDB`

### ❌ Vấn Đề: "Port 5000 already in use"

**Giải Pháp:**
```powershell
# Tìm process dùng port
netstat -ano | findstr :5000

# Hoặc để ASP.NET Core tự chọn port khác
dotnet run --no-build
```

### ❌ Vấn Đề: "Package restore failed"

**Giải Pháp:**
```powershell
cd KetnoiORM
dotnet nuget locals all --clear
dotnet restore
```

---

## 📦 Dependencies

Project sử dụng các package sau:

```xml
<ItemGroup>
	<PackageReference Include="Microsoft.EntityFrameworkCore" Version="10.0.0" />
	<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="10.0.0" />
	<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="10.0.0" />
</ItemGroup>
```

---

## 🎨 Các Tính Năng Chính

✅ **CRUD Complete**: Create, Read, Update, Delete  
✅ **ORM with EF Core**: Không cần viết SQL trực tiếp  
✅ **Search Function**: Tìm kiếm theo tên sách/tác giả  
✅ **Responsive UI**: Bootstrap 5 - chạy tốt trên mobile  
✅ **Data Validation**: Validate dữ liệu client & server  
✅ **Error Handling**: Xử lý lỗi toàn diện  
✅ **Logging**: Ghi log lỗi chi tiết  

---

## 📊 Cấu Trúc Database

```sql
-- Bảng Books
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

-- Indexes
CREATE INDEX IX_Books_Title ON Books(Title);
CREATE INDEX IX_Books_Author ON Books(Author);
```

---

## 📝 Cách Push Code Lên GitHub

```bash
# 1. Khởi tạo repo (nếu chưa có)
git init
git add .
git commit -m "Initial commit: CRUD Book Management"

# 2. Thêm remote
git remote add origin https://github.com/your-username/KetnoiORM.git

# 3. Push code
git branch -M main
git push -u origin main

# 4. Tạo README trên GitHub
# (README.md sẽ hiển thị tự động)
```

---

## 🎬 Ghi Video Thuyết Minh

**Nội dung cần giải thích:**

1. **Giới thiệu dự án** (1-2 phút)
   - Tên, mục đích, công nghệ

2. **Kiến trúc & cấu trúc dự án** (2-3 phút)
   - Thư mục, Model, Repository, Controller, Views

3. **ORM & Entity Framework Core** (2-3 phút)
   - DbContext, DbSet, LINQ queries

4. **CRUD Operations Demo** (5-7 phút)
   - CREATE: Thêm sách mới ✅
   - READ: Xem danh sách, tìm kiếm ✅
   - UPDATE: Chỉnh sửa sách ✅
   - DELETE: Xóa sách ✅

5. **Database & SQL** (1-2 phút)
   - Schema, indexes, sample data

6. **Code Walk-through** (3-5 phút)
   - BookRepository.cs - các method CRUD
   - BooksController.cs - xử lý request
   - Views - thành phần giao diện

---

## ✅ Checklist Trước Khi Nộp

- [ ] Database `KetnoiORMDB` đã tạo với bảng `Books`
- [ ] Code được push lên GitHub với commit message rõ ràng
- [ ] README.md và hướng dẫn đầy đủ
- [ ] Tất cả chức năng CRUD hoạt động bình thường
- [ ] Không có lỗi build hoặc runtime errors
- [ ] Có video thuyết minh (3-5 phút)
- [ ] Code follow best practices (comments, error handling, etc.)

---

**🎉 Chúc bạn thành công với bài tập!**

Nếu có vấn đề, hãy kiểm tra:
1. Connection string
2. Database tồn tại & có bảng Books
3. .NET 10.0 SDK installed
4. Tất cả NuGet packages restore thành công

---

*Cập nhật: 2026-06-15*
