using System.ComponentModel.DataAnnotations;

public class CreateAuthorDto
{
    [Required]
    public string? Name { get; set; }

    [EmailAddress]
    public string? Email { get; set; }
}
