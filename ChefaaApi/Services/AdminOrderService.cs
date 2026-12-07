using ChefaaApi.Data;
using ChefaaApi.DTOs;
using ChefaaApi.Enums;
using ChefaaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ChefaaApi.Services;

public interface IAdminOrderService
{
    Task<List<OrderDto>> GetAllOrdersAsync(string? status);
    Task<ServiceResult<OrderDto>> UpdateStatusAsync(int orderId, string newStatus);
    Task<StatsDto> GetStatsAsync();
}

public class AdminOrderService : IAdminOrderService
{
    private readonly AppDbContext _db;

    // The only moves an admin is allowed to make
    private static readonly Dictionary<OrderStatus, OrderStatus[]> Allowed = new()
    {
        [OrderStatus.PendingApproval] = new[] { OrderStatus.Confirmed, OrderStatus.Cancelled },
        [OrderStatus.Confirmed] = new[] { OrderStatus.OutForDelivery, OrderStatus.Cancelled },
        [OrderStatus.OutForDelivery] = new[] { OrderStatus.Delivered },
    };

    public AdminOrderService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<OrderDto>> GetAllOrdersAsync(string? status)
    {
        var query = _db.Orders
            .AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.OrderItems).ThenInclude(i => i.Product)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) &&
            Enum.TryParse<OrderStatus>(status, true, out var parsed))
        {
            query = query.Where(o => o.Status == parsed);
        }

        var orders = await query.OrderByDescending(o => o.CreatedAt).ToListAsync();
        return orders.Select(ToDto).ToList();
    }

    public async Task<ServiceResult<OrderDto>> UpdateStatusAsync(int orderId, string newStatus)
    {
        if (!Enum.TryParse<OrderStatus>(newStatus, true, out var target) ||
            !Enum.IsDefined(target))
            return ServiceResult<OrderDto>.Fail("Invalid status.");

        var order = await _db.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);

        if (order == null)
            return ServiceResult<OrderDto>.Fail("Order not found.", 404);

        if (!Allowed.TryGetValue(order.Status, out var next) || !next.Contains(target))
            return ServiceResult<OrderDto>.Fail(
                $"Cannot change an order from {order.Status} to {target}.");

        // Rejecting or cancelling puts the stock back
        if (target == OrderStatus.Cancelled)
        {
            foreach (var item in order.OrderItems)
                item.Product!.StockQuantity += item.Quantity;
        }

        order.Status = target;
        await _db.SaveChangesAsync();

        return ServiceResult<OrderDto>.Ok(ToDto(order));
    }

    public async Task<StatsDto> GetStatsAsync()
    {
        var revenue = await _db.Orders
            .Where(o => o.Status == OrderStatus.Delivered)
            .SumAsync(o => (decimal?)o.TotalPrice) ?? 0m;

        return new StatsDto
        {
            TotalRevenue = revenue,
            TotalOrders = await _db.Orders.CountAsync(),
            PendingOrders = await _db.Orders.CountAsync(o => o.Status == OrderStatus.PendingApproval),
            ConfirmedOrders = await _db.Orders.CountAsync(o => o.Status == OrderStatus.Confirmed),
            OutForDeliveryOrders = await _db.Orders.CountAsync(o => o.Status == OrderStatus.OutForDelivery),
            DeliveredOrders = await _db.Orders.CountAsync(o => o.Status == OrderStatus.Delivered),
            CancelledOrders = await _db.Orders.CountAsync(o => o.Status == OrderStatus.Cancelled),
            TotalProducts = await _db.Products.CountAsync(),
            LowStockProducts = await _db.Products.CountAsync(p => p.StockQuantity <= 10),
            TotalCustomers = await _db.Users.CountAsync(u => u.Role == Role.Customer)
        };
    }

    private static OrderDto ToDto(Order o) => new()
    {
        OrderId = o.OrderId,
        CustomerName = o.Customer?.FullName ?? "",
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