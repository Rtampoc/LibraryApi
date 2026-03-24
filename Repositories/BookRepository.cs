using Microsoft.EntityFrameworkCore;

public class BookRepository : IBookRepository
{
    private readonly LibraryContext _context;

    public BookRepository(LibraryContext context)
    {
        _context = context;
    }

    // Returns only active books for the main dashboard table.
    public async Task<List<BookDto>> GetAllAsync()
    {
        return await _context.Books
            .AsNoTracking()
            .Where(b => b.IsActive)
            .Include(b => b.Author)
            .OrderBy(b => b.Title)
            .Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Genre = b.Genre,
                PublishedDate = b.PublishedDate,
                AuthorId = b.AuthorId,
                IsActive = b.IsActive,
                AuthorName = b.Author!.Name
            }).ToListAsync();
    }

    // Returns only inactive books for the recovery modal.
    public async Task<List<BookDto>> GetInactiveAsync()
    {
        return await _context.Books
            .AsNoTracking()
            .Where(b => !b.IsActive)
            .Include(b => b.Author)
            .OrderBy(b => b.Title)
            .Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Genre = b.Genre,
                PublishedDate = b.PublishedDate,
                AuthorId = b.AuthorId,
                IsActive = b.IsActive,
                AuthorName = b.Author!.Name
            }).ToListAsync();
    }

    // Filters books by title, genre, or author name and can optionally include inactive rows.
    public async Task<List<BookDto>> SearchAsync(string? term, bool includeInactive = false)
    {
        var query = _context.Books
            .AsNoTracking()
            .Include(b => b.Author)
            .AsQueryable();

        if (!includeInactive)
        {
            query = query.Where(b => b.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(term))
        {
            var search = term.Trim().ToLower();
            query = query.Where(b =>
                (b.Title != null && b.Title.ToLower().Contains(search)) ||
                (b.Genre != null && b.Genre.ToLower().Contains(search)) ||
                (b.Author != null && b.Author.Name != null && b.Author.Name.ToLower().Contains(search)));
        }

        return await query
            .OrderBy(b => b.Title)
            .Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Genre = b.Genre,
                PublishedDate = b.PublishedDate,
                AuthorId = b.AuthorId,
                IsActive = b.IsActive,
                AuthorName = b.Author!.Name
            })
            .ToListAsync();
    }

    // Loads a single book projection with author details.
    public async Task<BookDto?> GetByIdAsync(int id)
    {
        return await _context.Books
            .AsNoTracking()
            .Include(b => b.Author)
            .Where(b => b.Id == id)
            .Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Genre = b.Genre,
                PublishedDate = b.PublishedDate,
                AuthorId = b.AuthorId,
                IsActive = b.IsActive,
                AuthorName = b.Author!.Name
            }).FirstOrDefaultAsync();
    }

    // Persists a newly created local book.
    public async Task<Book> CreateAsync(Book book)
    {
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        return book;
    }

    // Guards book writes against invalid foreign keys.
    public async Task<bool> AuthorExistsAsync(int authorId)
        => await _context.Authors.AnyAsync(a => a.Id == authorId);

    // Updates editable fields for an existing book record.
    public async Task<bool> UpdateAsync(int id, Book updated)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return false;

        book.Title = updated.Title;
        book.Genre = updated.Genre;
        book.PublishedDate = updated.PublishedDate;
        book.AuthorId = updated.AuthorId;

        await _context.SaveChangesAsync();
        return true;
    }

    // Switches a book between active and inactive states.
    public async Task<bool> UpdateStatusAsync(int id, bool isActive)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return false;

        book.IsActive = isActive;
        await _context.SaveChangesAsync();
        return true;
    }

    // Soft-deletes a book by marking it inactive.
    public async Task<bool> DeleteAsync(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null || !book.IsActive) return false;

        book.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }

    // Counts active books for summary output.
    public async Task<int> GetTotalAsync()
        => await _context.Books.CountAsync(b => b.IsActive);

    // Groups active books by genre for dashboard charting.
    public async Task<List<object>> GetByGenreAsync()
    {
        return await _context.Books
            .Where(b => b.IsActive)
            .GroupBy(b => b.Genre)
            .Select(g => new { Genre = g.Key, Count = g.Count() })
            .Cast<object>()
            .ToListAsync();
    }

    // Returns the newest active book with a publish date.
    public async Task<BookDto?> GetMostRecentAsync()
    {
        return await _context.Books
            .AsNoTracking()
            .Where(b => b.IsActive && b.PublishedDate != null)
            .Include(b => b.Author)
            .OrderByDescending(b => b.PublishedDate)
            .Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Genre = b.Genre,
                PublishedDate = b.PublishedDate,
                AuthorId = b.AuthorId,
                IsActive = b.IsActive,
                AuthorName = b.Author!.Name
            })
            .FirstOrDefaultAsync();
    }
}
