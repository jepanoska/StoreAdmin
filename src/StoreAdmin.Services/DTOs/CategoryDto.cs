using System.ComponentModel.DataAnnotations;

namespace StoreAdmin.Services.DTOs;

/// <summary>DTO категории.</summary>
public class CategoryDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Название категории обязательно")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Название от 2 до 100 символов")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public int ProductCount { get; set; }
}
