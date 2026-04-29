using Luminos.DAL.Entities;

namespace Luminos.BLL.Services;

public interface IOrderService
{
    Task<(AuthResult Result, int OrderId)> CreateOrderAsync(string userId, CheckoutDto dto);
    Task<OrderDetailDto?> GetByIdAsync(int id, string? userId = null);
    Task<List<OrderSummaryDto>> GetUserOrdersAsync(string userId);
    Task<AuthResult> UpdateStatusAsync(int id, OrderStatus newStatus);
    Task<PagedResult<OrderSummaryDto>> GetAllAsync(int page, int pageSize, OrderStatus? status = null);
}

public record CheckoutDto(string RecipientName, string RecipientPhone, string ShippingAddress);
public record OrderSummaryDto(int Id, OrderStatus Status, decimal TotalAmount, DateTime CreatedAt);
public record OrderDetailDto(int Id, OrderStatus Status, string RecipientName, string RecipientPhone, string ShippingAddress, decimal TotalAmount, DateTime CreatedAt, List<OrderItemDto> Items);
public record OrderItemDto(int ProductId, string ProductName, decimal UnitPrice, int Quantity, decimal Subtotal);
