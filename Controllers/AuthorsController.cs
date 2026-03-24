using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorsController : ControllerBase
    {
        private readonly LibraryContext _context;

        public AuthorsController(LibraryContext context)
        {
            _context = context;
        }

        // Lists all authors for dropdowns and reference views.
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _context.Authors
                .AsNoTracking()
                .OrderBy(a => a.Name)
                .ToListAsync());
        }

        // Searches authors by name or email.
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? q)
        {
            var query = _context.Authors
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var search = q.Trim().ToLower();
                query = query.Where(a =>
                    (a.Name != null && a.Name.ToLower().Contains(search)) ||
                    (a.Email != null && a.Email.ToLower().Contains(search)));
            }

            return Ok(await query
                .OrderBy(a => a.Name)
                .ToListAsync());
        }

        // Fetches one author by id.
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var author = await _context.Authors
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);

            if (author == null)
            {
                return NotFound("Author not found");
            }

            return Ok(author);
        }

        // Returns books for a single author using an explicit join query.
        [HttpGet("{id}/books")]
        public async Task<IActionResult> GetBooks(int id)
        {
            var authorExists = await _context.Authors.AnyAsync(a => a.Id == id);
            if (!authorExists)
            {
                return NotFound("Author not found");
            }

            var books = await (
                from book in _context.Books.AsNoTracking()
                join author in _context.Authors.AsNoTracking() on book.AuthorId equals author.Id
                where author.Id == id
                orderby book.Title
                select new AuthorBookDto
                {
                    Id = book.Id,
                    Title = book.Title,
                    Genre = book.Genre,
                    IsActive = book.IsActive
                })
                .ToListAsync();

            return Ok(books);
        }

        // Counts how many books belong to each author.
        [HttpGet("summary/book-counts")]
        public async Task<IActionResult> BookCounts()
        {
            var counts = await _context.Authors
                .AsNoTracking()
                .GroupJoin(
                    _context.Books.AsNoTracking(),
                    author => author.Id,
                    book => book.AuthorId,
                    (author, books) => new AuthorBookCountDto
                    {
                        AuthorId = author.Id,
                        AuthorName = author.Name,
                        BookCount = books.Count()
                    })
                .OrderByDescending(x => x.BookCount)
                .ThenBy(x => x.AuthorName)
                .ToListAsync();

            return Ok(counts);
        }

        // Creates a new author record.
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAuthorDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var author = new Author
            {
                Name = dto.Name?.Trim(),
                Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim()
            };

            _context.Authors.Add(author);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = author.Id }, author);
        }

        // Updates author fields used by the app.
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateAuthorDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var author = await _context.Authors.FindAsync(id);
            if (author == null)
            {
                return NotFound("Author not found");
            }

            author.Name = dto.Name?.Trim();
            author.Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim();

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // Deletes an author only when no books still reference it.
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var author = await _context.Authors
                .Include(a => a.Books)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (author == null)
            {
                return NotFound("Author not found");
            }

            if (author.Books?.Any() == true)
            {
                return BadRequest("Cannot delete an author with books");
            }

            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
