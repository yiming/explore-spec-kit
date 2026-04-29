using Luminos.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Luminos.Web.Controllers;

[Route("api/orders")]
[ApiController]
[Authorize]
public class OrderApiController : Controller
{
    private readonly IOrderService _orderService;
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public OrderApiController(IOrderService orderService) => _orderService = orderService;

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CheckoutDto dto)
    {
        var (result, orderId) = await _orderService.CreateOrderAsync(UserId, dto);
        if (!result.Succeeded) return result.Error!.Contains("不足") ? Conflict(new { error = result.Error }) : BadRequest(new { error = result.Error });
        return StatusCode(201, new { orderId });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrder(int id)
    {
        var order = await _orderService.GetByIdAsync(id);
        if (order is null) return NotFound();
        if (order.Id != id) return NotFound();
        // 確認是自己的訂單
        var orderCheck = await _orderService.GetByIdAsync(id, UserId);
        if (orderCheck is null) return Forbid();
        return Ok(order);
    }
}
