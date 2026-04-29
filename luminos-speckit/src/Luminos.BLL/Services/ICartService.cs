namespace Luminos.BLL.Services;

public interface ICartService
{
    Task<CartDto> GetCartAsync(string userId);
    Task<CartDto> AddItemAsync(string userId, int productId, int quantity);
    Task<CartDto> UpdateItemAsync(string userId, int cartItemId, int quantity);
    Task<AuthResult> RemoveItemAsync(string userId, int cartItemId);
    Task ClearAsync(string userId);
}

public record CartDto(int Id, List<CartItemDto> Items, int TotalItems, decimal TotalAmount);
public record CartItemDto(int Id, int ProductId, string ProductName, decimal UnitPrice, int Quantity, decimal Subtotal, string? MainImage);
