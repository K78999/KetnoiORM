using KetnoiORM.Models;

namespace KetnoiORM.Repositories
{
    public interface IBookRepository
    {
        Task<List<Book>> GetAllBooksAsync();
        Task<Book?> GetBookByIdAsync(int id);
        Task<Book> AddBookAsync(Book book);
        Task<Book> UpdateBookAsync(Book book);
        Task<bool> DeleteBookAsync(int id);
        Task<List<Book>> SearchBooksAsync(string keyword);
        Task<List<Book>> GetBooksByPublisherAsync(string publisher);
        Task<List<Book>> GetBooksByYearAsync(int year);
        Task<List<Book>> GetBooksOrderedByPriceAsync(bool ascending = true);
        Task<bool> BookExistsAsync(int id);
        Task<int> GetTotalBooksCountAsync();
    }
}
