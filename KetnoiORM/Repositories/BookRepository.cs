using KetnoiORM.Data;
using KetnoiORM.Models;
using Microsoft.EntityFrameworkCore;

namespace KetnoiORM.Repositories
{
    /// <summary>
    /// Repository cho thực hiện các chức năng CRUD với Book
    /// Sử dụng kỹ thuật ORM (Object Relational-Mapping)
    /// </summary>
    public class BookRepository : IBookRepository
    {
        private readonly BookDbContext _context;

        public BookRepository(BookDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lấy tất cả sách từ database
        /// </summary>
        public async Task<List<Book>> GetAllBooksAsync()
        {
            try
            {
                return await _context.Books
                    .OrderByDescending(b => b.CreatedDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi lấy danh sách sách: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Lấy một sách theo ID
        /// </summary>
        public async Task<Book?> GetBookByIdAsync(int id)
        {
            try
            {
                return await _context.Books
                    .FirstOrDefaultAsync(b => b.BookId == id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi lấy sách có ID {id}: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Thêm sách mới vào database
        /// </summary>
        public async Task<Book> AddBookAsync(Book book)
        {
            try
            {
                if (book == null)
                    throw new ArgumentNullException(nameof(book));

                book.CreatedDate = DateTime.Now;
                _context.Books.Add(book);
                await _context.SaveChangesAsync();

                return book;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi thêm sách mới: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Cập nhật thông tin sách
        /// </summary>
        public async Task<Book> UpdateBookAsync(Book book)
        {
            try
            {
                if (book == null)
                    throw new ArgumentNullException(nameof(book));

                var existingBook = await _context.Books
                    .FirstOrDefaultAsync(b => b.BookId == book.BookId);

                if (existingBook == null)
                    throw new KeyNotFoundException($"Không tìm thấy sách có ID {book.BookId}");

                // Cập nhật các thuộc tính
                existingBook.Title = book.Title;
                existingBook.Author = book.Author;
                existingBook.Publisher = book.Publisher;
                existingBook.PublishedYear = book.PublishedYear;
                existingBook.Price = book.Price;
                existingBook.Description = book.Description;
                existingBook.PageCount = book.PageCount;
                existingBook.ISBN = book.ISBN;
                existingBook.Quantity = book.Quantity;

                _context.Books.Update(existingBook);
                await _context.SaveChangesAsync();

                return existingBook;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi cập nhật sách: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Xóa sách khỏi database
        /// </summary>
        public async Task<bool> DeleteBookAsync(int id)
        {
            try
            {
                var book = await _context.Books
                    .FirstOrDefaultAsync(b => b.BookId == id);

                if (book == null)
                    throw new KeyNotFoundException($"Không tìm thấy sách có ID {id}");

                _context.Books.Remove(book);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi xóa sách: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Tìm kiếm sách theo từ khóa (tiêu đề, tác giả)
        /// </summary>
        public async Task<List<Book>> SearchBooksAsync(string keyword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(keyword))
                    return await GetAllBooksAsync();

                return await _context.Books
                    .Where(b => b.Title!.Contains(keyword) ||
                                b.Author!.Contains(keyword))
                    .OrderByDescending(b => b.CreatedDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi tìm kiếm sách: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Lấy sách theo nhà xuất bản
        /// </summary>
        public async Task<List<Book>> GetBooksByPublisherAsync(string publisher)
        {
            try
            {
                return await _context.Books
                    .Where(b => b.Publisher == publisher)
                    .OrderByDescending(b => b.CreatedDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi lấy sách theo nhà xuất bản: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Lấy sách theo năm xuất bản
        /// </summary>
        public async Task<List<Book>> GetBooksByYearAsync(int year)
        {
            try
            {
                return await _context.Books
                    .Where(b => b.PublishedYear == year)
                    .OrderByDescending(b => b.CreatedDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi lấy sách theo năm xuất bản: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Lấy danh sách sách được sắp xếp theo giá
        /// </summary>
        public async Task<List<Book>> GetBooksOrderedByPriceAsync(bool ascending = true)
        {
            try
            {
                var query = _context.Books.AsQueryable();

                if (ascending)
                    query = query.OrderBy(b => b.Price);
                else
                    query = query.OrderByDescending(b => b.Price);

                return await query.ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi sắp xếp sách theo giá: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Kiểm tra sự tồn tại của sách
        /// </summary>
        public async Task<bool> BookExistsAsync(int id)
        {
            try
            {
                return await _context.Books.AnyAsync(b => b.BookId == id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi kiểm tra sách: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Lấy số lượng sách tổng cộng
        /// </summary>
        public async Task<int> GetTotalBooksCountAsync()
        {
            try
            {
                return await _context.Books.CountAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi đếm số sách: {ex.Message}", ex);
            }
        }
    }
}
