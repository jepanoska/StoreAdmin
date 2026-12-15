using AutoMapper;
using StoreAdmin.Data.Entities;
using StoreAdmin.Services.DTOs;

namespace StoreAdmin.WebApi.Mapping;

/// <summary>Профиль AutoMapper для маппинга Entity ↔ DTO.</summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Product
        CreateMap<Product, ProductDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.Name : null));

        CreateMap<ProductDto, Product>()
            .ForMember(d => d.Category, o => o.Ignore())
            .ForMember(d => d.OrderItems, o => o.Ignore())
            .ForMember(d => d.ImagePath, o => o.Ignore());

        // Category
        CreateMap<Category, CategoryDto>()
            .ForMember(d => d.ProductCount, o => o.MapFrom(s => s.Products.Count));

        CreateMap<CategoryDto, Category>()
            .ForMember(d => d.Products, o => o.Ignore());

        // Order
        CreateMap<Order, OrderDto>()
            .ForMember(d => d.Username, o => o.MapFrom(s => s.User != null ? s.User.Username : null))
            .ForMember(d => d.Items, o => o.MapFrom(s => s.OrderItems));

        CreateMap<OrderItem, OrderItemDetailDto>()
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product != null ? s.Product.Name : null));

        // User
        CreateMap<User, UserDto>();
    }
}
