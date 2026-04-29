using Luminos.DAL;
using Luminos.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace Luminos.BLL.Services;

public class CartService : ICartService
{
    private readonly LuminosDbContext _db;
    public CartService(LuminosDbContext db) => _db = db;

    private async Task<ShoppingCart> GetOrCreateAsync(string userId)
    {
        var cart = await _db.ShoppingCarts.Include(c => c.Items).ThenInclude(i => i.Product).ThenInclude(p => p.Images)
                            .FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart is null)
        {
            cart = new ShoppingCart { UserId = userId };
            _db.ShoppingCarts.Add(cart);
            await _db.SaveChangesAsync();
        }
        return cart;
    }

    public async Task<CartDto> GetCartAsync(string userId)
    {
        var cart = await GetOrCreateAsync(userId);
        return ToDto(cart);
    }

    public async Task<CartDto> AddItemAsync(string userId, int productId, int quantity)
    {
        var cart = await GetOrCreateAsync(userId);
        var existing = cart.Items.FirstOrDefault(i => i.ProductId == productId);
        if (existing is not null)
        {
            existing.Quantity = Math.Min(99, existing.Quantity + quantity);
        }
        else
        {
            cart.Items.Add(new CartItem { CartId = cart.Id, ProductId = productId, Quantity = Math.Min(99, quantity) });
        }
        await _db.SaveChangesAsync();
        return await GetCartAsync(userId);
    }

    public async Task<CartDto> UpdateItemAsync(string userId, int cartItemId, int quantity)
    {
        var cart = await GetOrCreateAsync(userId);
        var item = cart.Items.FirstOrDefault(i => i.Id == cartItemId);
        if (item is not null)
        {
            item.Quantity = Math.Clamp(quantity, 1, 99);
            await _db.SaveChangesAsync();
        }
        return await GetCartAsync(userId);
    }

    public async Task<AuthResult> RemoveItemAsync(string userId, int cartItemId)
    {
        var cart = await GetOrCreateAsync(userId);
        var item = cart.Items.FirstOrDefault(i => i.Id == cartItemId);
        if (item is null) return new AuthResult(false, "CartItem 不存在");
        _db.CartItems.Remove(item);
        await _db.SaveChangesAsync();
        return new AuthResult(true);
    }

    public async Task ClearAsync(string userId)
    {
        var cart = await GetOrCreateAsync(userId);
        _db.CartItems.RemoveRange(cart.Items);
        await _db.SaveChangesAsync();
    }

    private static CartDto ToDto(ShoppingCart cart)
    {
        var items = cart.Items.Select(i =>
        {
            var price = i.Product?.Price ?? 0;
            return new CartItemDto(i.Id, i.ProductId, i.Product?.Name ?? "", price, i.Quantity, price * i.Quantity,
                i.Product?.Images.OrderBy(img => img.SortOrder).FirstOrDefault()?.ImagePath);
        }).ToList();
        return new CartDto(cart.Id, items, items.Sum(i => i.Quantity), items.Sum(i => i.Subtotal));
    }
}
