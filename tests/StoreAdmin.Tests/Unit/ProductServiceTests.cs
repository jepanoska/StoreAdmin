using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using StoreAdmin.Data.Entities;
using StoreAdmin.Repositories.Interfaces;
using StoreAdmin.Services.DTOs;
using StoreAdmin.Services.Implementations;
using StoreAdmin.Tests;

namespace StoreAdmin.Tests.Unit;

public class ProductServiceTests
{
    private readonly IMapper _mapper = TestMapper.Instance;

    [Fact]
    public async Task GetById_Returns_Dto_When_Product_Exists()
    {
        var repo = new Mock<IProductRepository>();
        repo.Setup(r => r.GetByIdWithCategoryAsync(1)).ReturnsAsync(new Product
        {
            Id = 1,
            Name = "Ноутбук",
            Price = 1000,
            Category = new Category { Id = 1, Name = "Ноутбуки" }
        });

        var service = new ProductService(repo.Object, _mapper, NullLogger<ProductService>.Instance);

        var result = await service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Ноутбук", result!.Name);
        Assert.Equal("Ноутбуки", result.CategoryName);
    }

    [Fact]
    public async Task Delete_Returns_False_When_Not_Found()
    {
        var repo = new Mock<IProductRepository>();
        repo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Product?)null);

        var service = new ProductService(repo.Object, _mapper, NullLogger<ProductService>.Instance);

        var result = await service.DeleteAsync(99);

        Assert.False(result);
    }

    [Fact]
    public async Task Create_Calls_Repository_And_Returns_Dto()
    {
        var repo = new Mock<IProductRepository>();
        var service = new ProductService(repo.Object, _mapper, NullLogger<ProductService>.Instance);

        var dto = new ProductDto { Name = "Мышь", Price = 500, CategoryId = 1, Stock = 10 };

        var result = await service.CreateAsync(dto);

        Assert.Equal("Мышь", result.Name);
        repo.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Once);
        repo.Verify(r => r.SaveAsync(), Times.Once);
    }
}
