using KetnoiORM.Models;
using KetnoiORM.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace KetnoiORM.Controllers
{
    public class BooksController : Controller
    {
        private readonly IBookRepository _bookRepository;
        private readonly ILogger<BooksController> _logger;

        public BooksController(IBookRepository bookRepository, ILogger<BooksController> logger)
        {
            _bookRepository = bookRepository;
            _logger = logger;
        }

        /// <summary>
        /// Hiển thị danh sách tất cả sách (READ)
        /// </summary>
        public async Task<IActionResult> Index(string? searchTerm)
        {
            try
            {
                List<Book> books;

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    books = await _bookRepository.SearchBooksAsync(searchTerm);
                    ViewBag.SearchTerm = searchTerm;
                }
                else
                {
                    books = await _bookRepository.GetAllBooksAsync();
                }

                return View(books);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy danh sách sách");
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi tải danh sách sách!";
                return View(new List<Book>());
            }
        }

        /// <summary>
        /// Hiển thị chi tiết một cuốn sách (READ)
        /// </summary>
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            try
            {
                var book = await _bookRepository.GetBookByIdAsync(id.Value);
                if (book == null)
                    return NotFound();

                return View(book);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Lỗi khi lấy chi tiết sách có ID {id}");
                TempData["ErrorMessage"] = "Có lỗi xảy ra!";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Hiển thị form tạo sách mới (CREATE - GET)
        /// </summary>
        public IActionResult Create()
        {
            return View();
        }

        /// <summary>
        /// Xử lý tạo sách mới (CREATE - POST)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Author,Publisher,PublishedYear,Price,Description,PageCount,ISBN,Quantity")] Book book)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _bookRepository.AddBookAsync(book);
                    TempData["SuccessMessage"] = "Sách được tạo thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Lỗi khi tạo sách mới");
                    ModelState.AddModelError("", "Có lỗi xảy ra khi tạo sách!");
                }
            }

            return View(book);
        }

        /// <summary>
        /// Hiển thị form chỉnh sửa sách (UPDATE - GET)
        /// </summary>
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            try
            {
                var book = await _bookRepository.GetBookByIdAsync(id.Value);
                if (book == null)
                    return NotFound();

                return View(book);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Lỗi khi lấy sách để chỉnh sửa ID {id}");
                TempData["ErrorMessage"] = "Có lỗi xảy ra!";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Xử lý chỉnh sửa sách (UPDATE - POST)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BookId,Title,Author,Publisher,PublishedYear,Price,Description,PageCount,ISBN,Quantity,CreatedDate")] Book book)
        {
            if (id != book.BookId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _bookRepository.UpdateBookAsync(book);
                    TempData["SuccessMessage"] = "Sách được cập nhật thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (KeyNotFoundException)
                {
                    return NotFound();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Lỗi khi cập nhật sách ID {id}");
                    ModelState.AddModelError("", "Có lỗi xảy ra khi cập nhật sách!");
                }
            }

            return View(book);
        }

        /// <summary>
        /// Hiển thị form xác nhận xóa sách (DELETE - GET)
        /// </summary>
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            try
            {
                var book = await _bookRepository.GetBookByIdAsync(id.Value);
                if (book == null)
                    return NotFound();

                return View(book);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Lỗi khi lấy sách để xóa ID {id}");
                TempData["ErrorMessage"] = "Có lỗi xảy ra!";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Xử lý xóa sách (DELETE - POST)
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _bookRepository.DeleteBookAsync(id);
                TempData["SuccessMessage"] = "Sách được xóa thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Lỗi khi xóa sách ID {id}");
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi xóa sách!";
                return RedirectToAction(nameof(Delete), new { id });
            }
        }
    }
}
