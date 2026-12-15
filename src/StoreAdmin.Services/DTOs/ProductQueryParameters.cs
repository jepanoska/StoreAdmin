namespace StoreAdmin.Services.DTOs;

/// <summary>Параметры запроса списка товаров: поиск, фильтр, сортировка, пагинация.</summary>
public class ProductQueryParameters
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string SortBy { get; set; } = "id";
    public bool Descending { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
