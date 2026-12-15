using System.ComponentModel.DataAnnotations;

namespace StoreAdmin.Services.DTOs;

/// <summary>DTO для создания заказа.</summary>
public class OrderCreateDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Укажите пользователя")]
    public int UserId { get; set; }

    [StringLength(20)]
    public string Status { get; set; } = "New";

    [Required, MinLength(1, ErrorMessage = "Заказ должен содержать хотя бы одну позицию")]
    public List<OrderItemDto> Items { get; set; } = new();
}
