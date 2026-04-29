using Luminos.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Luminos.Web.Controllers;

[Authorize]
public class AccountOrdersController : Controller
{
    private readonly IOrderService _orderService;
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public AccountOrdersController(IOrderService orderService) => _orderService = orderService;

    [HttpGet("/account/orders")]
    public async Task<IActionResult> Index()
    {
        var orders = await _orderService.GetUserOrdersAsync(UserId);
        return View(orders);
    }

    [HttpGet("/account/orders/{id}")]
    public async Task<IActionResult> Detail(int id)
    {
        var order = await _orderService.GetByIdAsync(id, UserId);
        if (order is null) return Forbid();
        return View(order);
    }
}
