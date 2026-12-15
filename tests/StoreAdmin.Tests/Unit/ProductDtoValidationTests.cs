using System.ComponentModel.DataAnnotations;
using StoreAdmin.Services.DTOs;

namespace StoreAdmin.Tests.Unit;

public class ProductDtoValidationTests
{
    [Fact]
    public void Invalid_DTO_Returns_ValidationErrors()
    {
        var dto = new ProductDto { Name = "A", Price = -10, CategoryId = 1 };
        var context = new ValidationContext(dto);
        var results = new List<ValidationResult>();

        bool isValid = Validator.TryValidateObject(dto, context, results, true);

        Assert.False(isValid);
        Assert.Equal(2, results.Count); // Name слишком короткое + Price вне диапазона
    }

    [Fact]
    public void Valid_DTO_Passes_Validation()
    {
        var dto = new ProductDto { Name = "Ноутбук", Price = 1000, CategoryId = 1 };
        var context = new ValidationContext(dto);
        var results = new List<ValidationResult>();

        bool isValid = Validator.TryValidateObject(dto, context, results, true);

        Assert.True(isValid);
        Assert.Empty(results);
    }
}
