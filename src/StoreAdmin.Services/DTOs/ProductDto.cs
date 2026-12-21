using System.ComponentModel.DataAnnotations;

namespace StoreAdmin.Services.DTOs;

/// <summary>DTO товара с валидацией.</summary>
public class ProductDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Название обязательно")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Название должно быть от 3 до 200 символов")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [StringLength(2000)]
    public string? Specifications { get; set; }

    [Range(0.01, 1000000, ErrorMessage = "Цена должна быть от 0.01 до 1 000 000")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Остаток не может быть отрицательным")]
    public int Stock { get; set; }

    public string? ImagePath { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Укажите категорию")]
    public int CategoryId { get; set; }

    public string? CategoryName { get; set; }
}
