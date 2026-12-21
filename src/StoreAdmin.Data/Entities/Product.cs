using System.ComponentModel.DataAnnotations;

namespace StoreAdmin.Data.Entities;

/// <summary>Товар.</summary>
public class Product
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    /// <summary>Характеристики товара: по строке на характеристику, формат «Ключ: значение».</summary>
    [StringLength(2000)]
    public string? Specifications { get; set; }

    [Range(0.01, 1000000)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    /// <summary>Путь до загруженного файла-изображения.</summary>
    public string? ImagePath { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
