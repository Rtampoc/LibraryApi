public interface IBookRepository
{
    Task<List<BookDto>> GetAllAsync();
    Task<List<BookDto>> GetInactiveAsync();
    Task<List<BookDto>> SearchAsync(string? term, bool includeInactive = false);
    Task<BookDto?> GetByIdAsync(int id);
    Task<Book> CreateAsync(Book book);
    Task<bool> AuthorExistsAsync(int authorId);
    Task<bool> UpdateAsync(int id, Book book);
    Task<bool> UpdateStatusAsync(int id, bool isActive);
    Task<bool> DeleteAsync(int id);
    Task<int> GetTotalAsync();
    Task<List<object>> GetByGenreAsync();
    Task<BookDto?> GetMostRecentAsync();
}
