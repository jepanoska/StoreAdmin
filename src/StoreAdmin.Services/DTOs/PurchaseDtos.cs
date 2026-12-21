using System.ComponentModel.DataAnnotations;

namespace StoreAdmin.Services.DTOs;

/// <summary>Позиция при оформлении заказа из корзины.</summary>
public class PurchaseItemDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Некорректный идентификатор товара")]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Количество должно быть больше нуля")]
    public int Quantity { get; set; }
}

/// <summary>Запрос на покупку товаров из корзины.</summary>
public class PurchaseRequestDto
{
    [Required(ErrorMessage = "Корзина пуста")]
    [MinLength(1, ErrorMessage = "Корзина пуста")]
    public List<PurchaseItemDto> Items { get; set; } = new();
}
