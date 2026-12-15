using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using StoreAdmin.Data.Entities;
using StoreAdmin.Repositories.Interfaces;
using StoreAdmin.Services.Implementations;
using StoreAdmin.Tests;

namespace StoreAdmin.Tests.Unit;

public class CategoryServiceTests
{
    private readonly IMapper _mapper = TestMapper.Instance;

    [Fact]
    public async Task Delete_Category_With_Products_Throws()
    {
        var repo = new Mock<ICategoryRepository>();
        repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Category
        {
            Id = 1,
            Name = "Ноутбуки",
            Products = new List<Product> { new() { Id = 1, Name = "Ноутбук" } }
        });

        var service = new CategoryService(repo.Object, _mapper, NullLogger<CategoryService>.Instance);

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.DeleteAsync(1));
    }
}
