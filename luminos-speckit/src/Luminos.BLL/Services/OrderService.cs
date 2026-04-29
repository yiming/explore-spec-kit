using Luminos.DAL;
using Luminos.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace Luminos.BLL.Services;

public class OrderService : IOrderService
{
    private readonly LuminosDbContext _db;
    private readonly ICartService _cartService;

    private static readonly Dictionary<OrderStatus, OrderStatus[]> AllowedTransitions = new()
    {
        [OrderStatus.Pending]   = [OrderStatus.Paid, OrderStatus.Cancelled],
        [OrderStatus.Paid]      = [OrderStatus.Shipped, OrderStatus.Cancelled],
        [OrderStatus.Shipped]   = [OrderStatus.Done],
        [OrderStatus.Done]      = [],
        [OrderStatus.Cancelled] = []
    };

    public OrderService(LuminosDbContext db, ICartService cartService)
    {
        _db = db;
        _cartService = cartService;
    }

    public async Task<(AuthResult Result, int OrderId)> CreateOrderAsync(string userId, CheckoutDto dto)
    {
        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var cart = await _db.ShoppingCarts.Include(c => c.Items).ThenInclude(i => i.Product)
                                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart is null || !cart.Items.Any())
                return (new AuthResult(false, "購物車是空的"), 0);

            // 驗證庫存與商品狀態
            foreach (var item in cart.Items)
            {
                if (item.Product is null || !item.Product.IsActive)
                    return (new AuthResult(false, $"商品「{item.Product?.Name ?? "未知"}」已下架"), 0);
                if (item.Product.Stock < item.Quantity)
                    return (new AuthResult(false, $"商品「{item.Product.Name}」庫存不足（剩餘 {item.Product.Stock} 件，需要 {item.Quantity} 件）"), 0);
            }

            // 建立訂單快照
            var order = new Order
            {
                UserId = userId,
                Status = OrderStatus.Pending,
                RecipientName = dto.RecipientName,
                RecipientPhone = dto.RecipientPhone,
                ShippingAddress = dto.ShippingAddress,
                TotalAmount = cart.Items.Sum(i => i.Product!.Price * i.Quantity),
                Items = cart.Items.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product!.Name,
                    UnitPrice = i.Product.Price,
                    Quantity = i.Quantity
                }).ToList()
            };
            _db.Orders.Add(order);

            // 扣減庫存
            foreach (var item in cart.Items)
            {
                item.Product!.Stock -= item.Quantity;
                item.Product.UpdatedAt = DateTime.UtcNow;
            }

            // 清空購物車
            _db.CartItems.RemoveRange(cart.Items);

            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            return (new AuthResult(true), order.Id);
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<OrderDetailDto?> GetByIdAsync(int id, string? userId = null)
    {
        var order = await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
        if (order is null) return null;
        if (userId is not null && order.UserId != userId) return null;
        return ToDetail(order);
    }

    public async Task<List<OrderSummaryDto>> GetUserOrdersAsync(string userId) =>
        await _db.Orders.Where(o => o.UserId == userId).OrderByDescending(o => o.CreatedAt)
                        .Select(o => new OrderSummaryDto(o.Id, o.Status, o.TotalAmount, o.CreatedAt))
                        .ToListAsync();

    public async Task<AuthResult> UpdateStatusAsync(int id, OrderStatus newStatus)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order is null) return new AuthResult(false, "訂單不存在");

        if (!AllowedTransitions[order.Status].Contains(newStatus))
            return new AuthResult(false, $"訂單狀態 {order.Status} 不允許轉換為 {newStatus}");

        order.Status = newStatus;
        order.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return new AuthResult(true);
    }

    public async Task<PagedResult<OrderSummaryDto>> GetAllAsync(int page, int pageSize, OrderStatus? status = null)
    {
        var query = _db.Orders.AsQueryable();
        if (status.HasValue) query = query.Where(o => o.Status == status.Value);
        query = query.OrderByDescending(o => o.CreatedAt);
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize)
            .Select(o => new OrderSummaryDto(o.Id, o.Status, o.TotalAmount, o.CreatedAt))
            .ToListAsync();
        return new PagedResult<OrderSummaryDto>(items, total, page, pageSize, (int)Math.Ceiling(total / (double)pageSize));
    }

    private static OrderDetailDto ToDetail(Order o) =>
        new(o.Id, o.Status, o.RecipientName, o.RecipientPhone, o.ShippingAddress, o.TotalAmount, o.CreatedAt,
            o.Items.Select(i => new OrderItemDto(i.ProductId, i.ProductName, i.UnitPrice, i.Quantity, i.UnitPrice * i.Quantity)).ToList());
}
