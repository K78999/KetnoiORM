# 📝 Hướng Dẫn Commit Message & Push Lên GitHub

## 🎯 Quy Tắc Commit Message Tốt

### Format Chuẩn

```
<type>(<scope>): <subject>

<body>

<footer>
```

### Ví Dụ

```
feat(book): Add CRUD functionality for Book management

- Implement BookRepository with async methods
- Create BooksController with all CRUD operations
- Add UI views for Create, Read, Update, Delete
- Implement search and filter functionality

Closes #1, Relates #2
```

---

## 📚 Các Loại Commit (Type)

| Type | Mô Tả | Ví Dụ |
|------|-------|--------|
| **feat** | Thêm tính năng mới | `feat(book): Add search functionality` |
| **fix** | Sửa lỗi | `fix(book): Fix delete confirmation modal` |
| **refactor** | Tái cấu trúc code | `refactor(repository): Optimize LINQ queries` |
| **docs** | Cập nhật documentation | `docs: Add API documentation` |
| **style** | Format code (không ảnh hưởng logic) | `style: Format code with prettier` |
| **test** | Thêm/sửa tests | `test(book): Add test for AddBookAsync` |
| **chore** | Cập nhật dependencies | `chore: Update EntityFrameworkCore to 10.0.0` |
| **ci** | CI/CD changes | `ci: Add GitHub Actions workflow` |

---

## 🌳 Các Commit Cho Dự Án Này

### Commit 1: Initial Commit
```
git init
git add .
git commit -m "Initial commit: Project setup with .NET 10"
```

### Commit 2: Model & Database
```
git add KetnoiORM/Models/Book.cs KetnoiORM/Database/
git commit -m "feat(db): Create Book model and database schema

- Add Book entity with all properties
- Create database initialization script
- Add SQL indexes for performance"
```

### Commit 3: Data Access Layer
```
git add KetnoiORM/Data/ KetnoiORM/Repositories/
git commit -m "feat(data): Implement Entity Framework Core with Repository Pattern

- Create BookDbContext for ORM mapping
- Implement IBookRepository interface
- Add BookRepository with CRUD operations
- Support async/await pattern for scalability"
```

### Commit 4: Controller & Business Logic
```
git add KetnoiORM/Controllers/BooksController.cs
git commit -m "feat(controller): Add BooksController with CRUD endpoints

- Implement Create, Read, Update, Delete actions
- Add error handling and logging
- Implement search functionality
- Add validation for input data"
```

### Commit 5: Views & UI
```
git add KetnoiORM/Views/Books/
git commit -m "feat(ui): Add responsive Bootstrap views for CRUD operations

- Create Index view with search and pagination
- Add Create form with validation
- Add Edit form with pre-filled data
- Add Delete confirmation modal
- Add Details view with all book information
- Implement responsive design for mobile devices"
```

### Commit 6: Dependency Injection & Configuration
```
git add KetnoiORM/Program.cs KetnoiORM/appsettings.json
git commit -m "feat(config): Setup Dependency Injection and Database Connection

- Register DbContext with SQL Server
- Configure repository dependency injection
- Add connection string to appsettings.json
- Setup logging and error handling"
```

### Commit 7: Documentation
```
git add KetnoiORM/README.md KetnoiORM/QUICK_START.md
git commit -m "docs: Add comprehensive documentation and guides

- Add README with project overview
- Create Quick Start guide with setup instructions
- Add Repository Pattern explanation
- Include SQL query references
- Add troubleshooting guide"
```

### Commit 8: Final - Add .gitignore
```
git add .gitignore
git commit -m "chore: Add .gitignore to exclude build artifacts

- Ignore bin/ and obj/ directories
- Ignore Visual Studio artifacts
- Ignore local configuration files"
```

---

## 🚀 Các Bước Push Lên GitHub

### 1️⃣ Chuẩn Bị Repository (Lần Đầu)

```bash
cd E:\Congngheweb\KetnoiORM

# Khởi tạo git (nếu chưa)
git init

# Thêm tất cả files
git add .

# Tạo initial commit
git commit -m "Initial commit: KetnoiORM - Book Management CRUD"

# Thêm remote repository
git remote add origin https://github.com/YOUR_USERNAME/KetnoiORM.git

# Rename branch để match GitHub
git branch -M main

# Push lên GitHub
git push -u origin main
```

### 2️⃣ Lần Tiếp Theo (Sau Khi Có Thay Đổi)

```bash
# Xem status
git status

# Thêm files thay đổi
git add .

# Commit với message rõ ràng
git commit -m "feat(book): Add book validation rules

- Validate title length
- Check for duplicate ISBN
- Validate price > 0"

# Push lên GitHub
git push
```

### 3️⃣ Push Một File Cụ Thể

```bash
# Chỉ add 1 file
git add KetnoiORM/Models/Book.cs

# Commit
git commit -m "feat(model): Update Book model with new properties"

# Push
git push
```

---

## 📊 Timeline Commit Mẫu

```
Initial commit
	↓
feat(db): Database schema and migrations
	↓
feat(data): Repository pattern implementation
	↓
feat(controller): CRUD endpoints
	↓
feat(ui): Razor views and forms
	↓
feat(config): Dependency injection setup
	↓
docs: Documentation and guides
	↓
chore: Gitignore and cleanup
	↓
Final: Ready for submission
```

---

## 🔍 Kiểm Tra Commit

### Xem Git Log
```bash
# Xem tất cả commits
git log

# Xem mỗi commit 1 dòng
git log --oneline

# Xem commits của 1 tác giả
git log --author="Your Name"

# Xem commits trong 1 tuần qua
git log --since="1 week ago"
```

### Xem Thay Đổi
```bash
# Xem những files chưa commit
git status

# Xem diff của 1 file
git diff KetnoiORM/Models/Book.cs

# Xem những thay đổi đã stage
git diff --cached
```

---

## ⚠️ Những Lỗi Thường Gặp & Cách Fix

### ❌ "fatal: not a git repository"
```bash
# Fix: Khởi tạo git
git init
```

### ❌ "Could not read Username"
```bash
# Fix: Configure git user
git config --local user.name "Your Name"
git config --local user.email "your.email@example.com"

# Global (toàn bộ máy)
git config --global user.name "Your Name"
git config --global user.email "your.email@example.com"
```

### ❌ "Nothing to commit"
```bash
# Fix: Add files trước khi commit
git add .
git commit -m "Your message"
```

### ❌ "Rejected push"
```bash
# Fix: Pull changes trước
git pull origin main
# Resolve conflicts nếu có
git push
```

### ❌ "Committed wrong file"
```bash
# Undo last commit nhưng keep changes
git reset --soft HEAD~1

# Undo last commit và mất changes
git reset --hard HEAD~1
```

---

## 📋 Checklist Trước Khi Push

- [ ] Code hoạt động bình thường (không có errors)
- [ ] Tất cả files cần thiết đã add
- [ ] Commit message rõ ràng & có ý nghĩa
- [ ] Không push sensitive data (passwords, keys)
- [ ] .gitignore bao gồm tất cả files không cần thiết
- [ ] Có README.md và documentation
- [ ] Code follow naming conventions
- [ ] Path của GitHub repository đúng

---

## 🎬 Example GitHub Commits

Xem ví dụ commit messages tốt từ các project nổi tiếng:

- [Angular Commit Guidelines](https://github.com/angular/angular/blob/main/CONTRIBUTING.md#-commit-message-format)
- [Conventional Commits](https://www.conventionalcommits.org/)
- [OpenStack Git Commit Guidelines](https://docs.openstack.org/infra/manual/commiters.html#commit-message-format)

---

## 📸 GitHub Repository Structure

```
KetnoiORM/
├── README.md              # Project description
├── QUICK_START.md         # Setup guide
├── REPOSITORY_PATTERN.md  # Architecture explanation
├── .gitignore            # Ignore files
├── KetnoiORM/
│   ├── Models/
│   ├── Controllers/
│   ├── Data/
│   ├── Repositories/
│   ├── Views/
│   ├── Database/
│   ├── Program.cs
│   ├── appsettings.json
│   └── KetnoiORM.csproj
└── KetnoiORM.slnx        # Solution file
```

---

## 🎯 Tổng Kết

**Commit Message Formula:**
```
<type>(<scope>): <short summary>

<detailed explanation if needed>

<references>
```

**Push Workflow:**
1. `git add .` - Add changes
2. `git commit -m "..."` - Commit với message tốt
3. `git push` - Push lên GitHub

**Best Practices:**
- ✅ Commit thường xuyên (hàng ngày)
- ✅ Message rõ ràng & mô tả
- ✅ Tránh commit khổng lồ
- ✅ Test trước khi commit
- ✅ Review code trước push

---

*Happy Committing! 🚀*
