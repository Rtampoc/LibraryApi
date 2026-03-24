using System.ComponentModel.DataAnnotations;

public class UpdateBookDto
{
    [Required]
    public string? Title { get; set; }

    public string? Genre { get; set; }

    public DateTime? PublishedDate { get; set; }

    [Required]
    public int AuthorId { get; set; }
}
