using System.ComponentModel.DataAnnotations;

public class Author
{
    public int Id { get; set; }

    [Required]
    public string? Name { get; set; }

    public string? Email { get; set; }

    public List<Book>? Books { get; set; }
}