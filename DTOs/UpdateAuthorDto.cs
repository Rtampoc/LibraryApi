using System.ComponentModel.DataAnnotations;

public class UpdateAuthorDto
{
    [Required]
    public string? Name { get; set; }

    [EmailAddress]
    public string? Email { get; set; }
}
