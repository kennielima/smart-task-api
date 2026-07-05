namespace aspnet.Models;

using System.ComponentModel.DataAnnotations;
public class AiRequestDto
{
    [Required]
    [MinLength(1)]
    public string? prompt { get; set; } = string.Empty;
}