using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookRepository _repo;
    private readonly IOpenLibraryService _openLibraryService;

    public BooksController(IBookRepository repo, IOpenLibraryService openLibraryService)
    {
        _repo = repo;
        _openLibraryService = openLibraryService;
    }

    // Lists active books for the main grid.
    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _repo.GetAllAsync());

    // Lists inactive books for reactivation workflows.
    [HttpGet("inactive")]
    public async Task<IActionResult> GetInactive()
        => Ok(await _repo.GetInactiveAsync());

    // Searches books by common text fields.
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? q, [FromQuery] bool includeInactive = false)
        => Ok(await _repo.SearchAsync(q, includeInactive));

    // Fetches one book by its local identifier.
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var data = await _repo.GetByIdAsync(id);
        if (data == null) return NotFound("Book not found");
        return Ok(data);
    }

    // Combines a local book with a best-effort public API match.
    [HttpGet("{id}/external-match")]
    public async Task<IActionResult> GetExternalMatch(int id, CancellationToken cancellationToken)
    {
        var localBook = await _repo.GetByIdAsync(id);
        if (localBook == null)
        {
            return NotFound("Book not found");
        }

        try
        {
            var externalMatch = await _openLibraryService.FindMatchAsync(localBook.Title, localBook.AuthorName, cancellationToken);
            if (externalMatch == null)
            {
                return NotFound("No Open Library match found for this book");
            }

            return Ok(new BookExternalLookupDto
            {
                LocalBook = localBook,
                ExternalMatch = externalMatch
            });
        }
        catch (HttpRequestException)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, "Open Library is currently unavailable");
        }
    }

    // Creates a new book after validating the referenced author.
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (!await _repo.AuthorExistsAsync(dto.AuthorId))
            return BadRequest("Author not found");

        var book = new Book
        {
            Title = dto.Title,
            Genre = dto.Genre,
            PublishedDate = dto.PublishedDate,
            AuthorId = dto.AuthorId
        };

        await _repo.CreateAsync(book);
        return CreatedAtAction(nameof(Get), new { id = book.Id }, book);
    }

    // Updates a book's editable fields.
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateBookDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (!await _repo.AuthorExistsAsync(dto.AuthorId))
            return BadRequest("Author not found");

        var success = await _repo.UpdateAsync(id, new Book
        {
            Title = dto.Title,
            Genre = dto.Genre,
            PublishedDate = dto.PublishedDate,
            AuthorId = dto.AuthorId
        });

        if (!success) return NotFound("Book not found");
        return NoContent();
    }

    // Soft-deletes a book by marking it inactive.
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _repo.DeleteAsync(id);
        if (!success) return NotFound("Book not found");
        return NoContent();
    }

    // Explicitly toggles whether a book appears in active views.
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateBookStatusDto dto)
    {
        var success = await _repo.UpdateStatusAsync(id, dto.IsActive);
        if (!success) return NotFound("Book not found");
        return NoContent();
    }

    // Returns the active-book total used by the dashboard summary card.
    [HttpGet("summary/total")]
    public async Task<IActionResult> Total()
        => Ok(await _repo.GetTotalAsync());

    // Returns grouped counts for the genre chart.
    [HttpGet("summary/genre")]
    public async Task<IActionResult> Genre()
        => Ok(await _repo.GetByGenreAsync());

    // Returns the most recent active book with a publish date.
    [HttpGet("summary/most-recent")]
    public async Task<IActionResult> MostRecent()
        => Ok(await _repo.GetMostRecentAsync());
}
