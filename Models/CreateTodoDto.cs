namespace aspnet.Models;

using System.ComponentModel.DataAnnotations;
public class CreateTodoDto
{
    [Required]
    [MinLength(1)]
    [MaxLength(100)]
    public string? Title { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
}