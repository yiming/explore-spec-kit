using Luminos.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Luminos.Web.Controllers;

[Route("api/cart")]
[ApiController]
[Authorize]
public class CartApiController : Controller
{
    private readonly ICartService _cartService;
    private readonly IProductService _productService;
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public CartApiController(ICartService cartService, IProductService productService)
    {
        _cartService = cartService;
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> GetCart() => Ok(await _cartService.GetCartAsync(UserId));

    [HttpPost("items")]
    public async Task<IActionResult> AddItem([FromBody] AddCartItemRequest req)
    {
        if (req.Quantity < 1 || req.Quantity > 99) return BadRequest(new { error = "數量必須在 1–99 之間" });
        var product = await _productService.GetByIdAsync(req.ProductId);
        if (product is null || !product.IsActive) return BadRequest(new { error = "商品不存在或已下架" });
        return Ok(await _cartService.AddItemAsync(UserId, req.ProductId, req.Quantity));
    }

    [HttpPut("items/{itemId}")]
    public async Task<IActionResult> UpdateItem(int itemId, [FromBody] UpdateCartItemRequest req)
    {
        if (req.Quantity < 1 || req.Quantity > 99) return BadRequest(new { error = "數量必須在 1–99 之間" });
        return Ok(await _cartService.UpdateItemAsync(UserId, itemId, req.Quantity));
    }

    [HttpDelete("items/{itemId}")]
    public async Task<IActionResult> RemoveItem(int itemId)
    {
        var result = await _cartService.RemoveItemAsync(UserId, itemId);
        return result.Succeeded ? NoContent() : NotFound(new { error = result.Error });
    }
}

public record AddCartItemRequest(int ProductId, int Quantity);
public record UpdateCartItemRequest(int Quantity);
