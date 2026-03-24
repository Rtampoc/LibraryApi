using System.Net.Http.Json;
using System.Text.Json.Serialization;

public class OpenLibraryService : IOpenLibraryService
{
    private readonly HttpClient _httpClient;

    public OpenLibraryService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // Looks up a best-effort external match for a local book using Open Library search.
    public async Task<OpenLibraryBookMatchDto?> FindMatchAsync(string? title, string? authorName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return null;
        }

        var query = $"search.json?title={Uri.EscapeDataString(title.Trim())}";
        if (!string.IsNullOrWhiteSpace(authorName))
        {
            query += $"&author={Uri.EscapeDataString(authorName.Trim())}";
        }

        query += "&limit=1";

        var response = await _httpClient.GetAsync(query, cancellationToken);
        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<OpenLibrarySearchResponse>(cancellationToken: cancellationToken);
        var match = payload?.Docs?.FirstOrDefault();

        if (match == null)
        {
            return null;
        }

        var key = match.Key;
        return new OpenLibraryBookMatchDto
        {
            Title = match.Title,
            AuthorName = match.AuthorName?.FirstOrDefault(),
            FirstPublishYear = match.FirstPublishYear,
            EditionCount = match.EditionCount,
            OpenLibraryKey = key,
            OpenLibraryUrl = string.IsNullOrWhiteSpace(key) ? null : $"https://openlibrary.org{key}"
        };
    }

    private sealed class OpenLibrarySearchResponse
    {
        [JsonPropertyName("docs")]
        public List<OpenLibraryDoc>? Docs { get; set; }
    }

    private sealed class OpenLibraryDoc
    {
        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("author_name")]
        public List<string>? AuthorName { get; set; }

        [JsonPropertyName("first_publish_year")]
        public int? FirstPublishYear { get; set; }

        [JsonPropertyName("edition_count")]
        public int? EditionCount { get; set; }

        [JsonPropertyName("key")]
        public string? Key { get; set; }
    }
}
