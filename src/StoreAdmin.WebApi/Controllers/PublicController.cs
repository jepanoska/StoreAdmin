using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreAdmin.Services.DTOs;
using StoreAdmin.Services.Interfaces;

namespace StoreAdmin.WebApi.Controllers;

/// <summary>
/// Публичные read-only эндпоинты для витрины магазина (доступны без авторизации).
/// </summary>
[ApiController]
[Route("api/public")]
[AllowAnonymous]
public class PublicController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly IOrderService _orderService;

    public PublicController(
        IProductService productService,
        ICategoryService categoryService,
        IOrderService orderService)
    {
        _productService = productService;
        _categoryService = categoryService;
        _orderService = orderService;
    }

    /// <summary>Каталог товаров (поиск, фильтр, сортировка, пагинация).</summary>
    [HttpGet("products")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProducts([FromQuery] ProductQueryParameters query)
        => Ok(await _productService.GetPagedAsync(query));

    /// <summary>Карточка товара по идентификатору.</summary>
    [HttpGet("products/{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProduct(int id)
    {
        var dto = await _productService.GetByIdAsync(id);
        return dto is null ? NotFound() : Ok(dto);
    }

    /// <summary>Список категорий для фильтра витрины.</summary>
    [HttpGet("categories")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCategories()
        => Ok(await _categoryService.GetAllAsync());

    /// <summary>Оформление заказа из корзины: создаёт заказ и уменьшает остатки товаров.</summary>
    [HttpPost("checkout")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Checkout([FromBody] PurchaseRequestDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var order = await _orderService.PurchaseAsync(dto);
        return Ok(order);
    }
}
