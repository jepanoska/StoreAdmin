using System.ComponentModel.DataAnnotations;

namespace StoreAdmin.Services.DTOs;

/// <summary>Позиция заказа.</summary>
public class OrderItemDto
{
    public int ProductId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Количество должно быть больше нуля")]
    public int Quantity { get; set; }
}
