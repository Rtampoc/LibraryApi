public interface IOpenLibraryService
{
    Task<OpenLibraryBookMatchDto?> FindMatchAsync(string? title, string? authorName, CancellationToken cancellationToken = default);
}
