using Luminos.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Luminos.Web.Controllers;

[Authorize]
public class CheckoutController : Controller
{
    private readonly ICartService _cartService;
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public CheckoutController(ICartService cartService) => _cartService = cartService;

    [HttpGet("/checkout")]
    public async Task<IActionResult> Index()
    {
        var cart = await _cartService.GetCartAsync(UserId);
        if (!cart.Items.Any()) return RedirectToAction("Index", "Product");
        return View(cart);
    }
}
