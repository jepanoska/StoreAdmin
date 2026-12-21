using AutoMapper;
using Microsoft.Extensions.Logging;
using StoreAdmin.Data.Entities;
using StoreAdmin.Repositories.Interfaces;
using StoreAdmin.Services.DTOs;
using StoreAdmin.Services.Interfaces;

namespace StoreAdmin.Services.Implementations;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _repo;
    private readonly IProductRepository _productRepo;
    private readonly IUserRepository _userRepo;
    private readonly IMapper _mapper;
    private readonly ILogger<OrderService> _logger;

    public OrderService(
        IOrderRepository repo,
        IProductRepository productRepo,
        IUserRepository userRepo,
        IMapper mapper,
        ILogger<OrderService> logger)
    {
        _repo = repo;
        _productRepo = productRepo;
        _userRepo = userRepo;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IEnumerable<OrderDto>> GetAllAsync()
    {
        var orders = await _repo.GetAllAsync();
        return _mapper.Map<IEnumerable<OrderDto>>(orders);
    }

    public async Task<OrderDto?> GetByIdAsync(int id)
    {
        var order = await _repo.GetByIdWithItemsAsync(id);
        return order is null ? null : _mapper.Map<OrderDto>(order);
    }

    public async Task<OrderDto> CreateAsync(OrderCreateDto dto)
    {
        var order = new Order
        {
            UserId = dto.UserId,
            Status = dto.Status,
            OrderDate = DateTime.UtcNow,
            OrderItems = new List<OrderItem>()
        };

        decimal total = 0;
        foreach (var item in dto.Items)
        {
            var product = await _productRepo.GetByIdAsync(item.ProductId)
                ?? throw new InvalidOperationException($"Товар #{item.ProductId} не найден");

            order.OrderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = product.Price
            });
            total += product.Price * item.Quantity;
        }
        order.TotalAmount = total;

        await _repo.AddAsync(order);
        await _repo.SaveAsync();

        var saved = await _repo.GetByIdWithItemsAsync(order.Id);
        _logger.LogInformation("Создан заказ #{Id} на сумму {Total}", order.Id, total);
        return _mapper.Map<OrderDto>(saved!);
    }

    public async Task<OrderDto> PurchaseAsync(PurchaseRequestDto dto)
    {
        if (dto.Items is null || dto.Items.Count == 0)
            throw new InvalidOperationException("Корзина пуста");

        var grouped = dto.Items
            .GroupBy(i => i.ProductId)
            .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
            .ToList();

        if (grouped.Any(g => g.Quantity <= 0))
            throw new InvalidOperationException("Количество товара должно быть больше нуля");

        var customer = await _userRepo.GetByUsernameAsync("customer")
            ?? throw new InvalidOperationException("Пользователь для оформления заказа не найден");

        var order = new Order
        {
            UserId = customer.Id,
            Status = "Paid",
            OrderDate = DateTime.UtcNow,
            OrderItems = new List<OrderItem>()
        };

        decimal total = 0;
        foreach (var line in grouped)
        {
            var product = await _productRepo.GetByIdAsync(line.ProductId)
                ?? throw new InvalidOperationException($"Товар #{line.ProductId} не найден");

            if (product.Stock < line.Quantity)
                throw new InvalidOperationException(
                    $"Недостаточно товара «{product.Name}» на складе: доступно {product.Stock} шт.");

            product.Stock -= line.Quantity;
            _productRepo.Update(product);

            order.OrderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = line.Quantity,
                UnitPrice = product.Price
            });
            total += product.Price * line.Quantity;
        }

        order.TotalAmount = total;

        await _repo.AddAsync(order);
        await _repo.SaveAsync();

        var saved = await _repo.GetByIdWithItemsAsync(order.Id);
        _logger.LogInformation("Оформлен заказ #{Id} на сумму {Total} (покупка из корзины)", order.Id, total);
        return _mapper.Map<OrderDto>(saved!);
    }

    public async Task<OrderDto?> UpdateStatusAsync(int id, string status)
    {
        var order = await _repo.GetByIdWithItemsAsync(id);
        if (order is null) return null;

        order.Status = status;
        _repo.Update(order);
        await _repo.SaveAsync();

        _logger.LogInformation("Статус заказа #{Id} изменён на '{Status}'", id, status);
        return _mapper.Map<OrderDto>(order);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var order = await _repo.GetByIdAsync(id);
        if (order is null) return false;

        _repo.Delete(order);
        await _repo.SaveAsync();

        _logger.LogInformation("Удалён заказ #{Id}", id);
        return true;
    }
}
