using ChefaaApi.Data;
using ChefaaApi.DTOs;
using ChefaaApi.Enums;
using ChefaaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ChefaaApi.Services;

public interface IOrderService
{
    Task<ServiceResult<OrderDto>> CreateOrderAsync(int userId, CreateOrderDto dto);
    Task<List<OrderDto>> GetMyOrdersAsync(int userId);
    Task<ServiceResult<OrderDto>> CancelOrderAsync(int userId, int orderId);
}

public class OrderService : IOrderService
{
    private readonly AppDbContext _db;

    public OrderService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ServiceResult<OrderDto>> CreateOrderAsync(int userId, CreateOrderDto dto)
    {
        if (dto.Items.Count == 0)
            return ServiceResult<OrderDto>.Fail("Your cart is empty.");

        // Merge duplicate product lines
        var requested = dto.Items
            .GroupBy(i => i.ProductId)
            .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
            .ToList();

        var ids = requested.Select(r => r.ProductId).ToList();

        await using var tx = await _db.Database.BeginTransactionAsync();

        var products = await _db.Products
            .Include(p => p.Category)
            .Where(p => ids.Contains(p.ProductId))
            .ToListAsync();

        if (products.Count != ids.Count)
            return ServiceResult<OrderDto>.Fail("One or more products no longer exist.");

        // Pass 1: validate everything before changing anything
        var needsPrescription = false;
        foreach (var r in requested)
        {
            var product = products.First(p => p.ProductId == r.ProductId);

            if (product.StockQuantity < r.Quantity)
                return ServiceResult<OrderDto>.Fail(
                    $"Not enough stock for {product.Name}. Available: {product.StockQuantity}.");

            if (product.Category!.RequiresPrescription)
                needsPrescription = true;
        }

        if (needsPrescription && string.IsNullOrWhiteSpace(dto.PrescriptionNote))
            return ServiceResult<OrderDto>.Fail(
                "A prescription note is required because your order contains prescription items.");

        // Pass 2: build the order and deduct stock
        var order = new Order
        {
            CustomerId = userId,
            DeliveryAddress = dto.DeliveryAddress.Trim(),
            PrescriptionNote = string.IsNullOrWhiteSpace(dto.PrescriptionNote)
                ? null
                : dto.PrescriptionNote.Trim(),
            Status = OrderStatus.PendingApproval
        };

        decimal total = 0;
        foreach (var r in requested)
        {
            var product = products.First(p => p.ProductId == r.ProductId);
            product.StockQuantity -= r.Quantity;
            total += product.Price * r.Quantity;

            order.OrderItems.Add(new OrderItem
            {
                Product = product,
                Quantity = r.Quantity,
                UnitPrice = product.Price // price is frozen at purchase time
            });
        }
        order.TotalPrice = total;

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        return ServiceResult<OrderDto>.Ok(ToDto(order));
    }

    public async Task<List<OrderDto>> GetMyOrdersAsync(int userId)
    {
        var orders = await _db.Orders
            .AsNoTracking()
            .Include(o => o.OrderItems).ThenInclude(i => i.Product)
            .Where(o => o.CustomerId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return orders.Select(ToDto).ToList();
    }

    public async Task<ServiceResult<OrderDto>> CancelOrderAsync(int userId, int orderId)
    {
        var order = await _db.Orders
            .Include(o => o.OrderItems).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.OrderId == orderId && o.CustomerId == userId);

        if (order == null)
            return ServiceResult<OrderDto>.Fail("Order not found.", 404);

        if (order.Status != OrderStatus.PendingApproval)
            return ServiceResult<OrderDto>.Fail("Only orders that are pending approval can be cancelled.");

        // Put the stock back
        foreach (var item in order.OrderItems)
            item.Product!.StockQuantity += item.Quantity;

        order.Status = OrderStatus.Cancelled;
        await _db.SaveChangesAsync();

        return ServiceResult<OrderDto>.Ok(ToDto(order));
    }

    private static OrderDto ToDto(Order o) => new()
    {
        OrderId = o.OrderId,
        DeliveryAddress = o.DeliveryAddress,
        PrescriptionNote = o.PrescriptionNote,
        TotalPrice = o.TotalPrice,
        Status = o.Status.ToString(),
        CreatedAt = o.CreatedAt,
        Items = o.OrderItems.Select(i => new OrderItemDto
        {
            ProductId = i.ProductId,
            ProductName = i.Product?.Name ?? "",
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice
        }).ToList()
    };
}