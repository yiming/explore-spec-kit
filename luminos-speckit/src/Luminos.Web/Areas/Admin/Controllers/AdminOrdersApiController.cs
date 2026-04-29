using Luminos.BLL.Services;
using Luminos.DAL.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Luminos.Web.Areas.Admin.Controllers;

[Route("api/admin/orders")]
[ApiController]
public class AdminOrdersApiController : AdminControllerBase
{
    private readonly IOrderService _svc;
    public AdminOrdersApiController(IOrderService svc) => _svc = svc;

    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] string? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        OrderStatus? statusFilter = null;
        if (!string.IsNullOrEmpty(status) && Enum.TryParse<OrderStatus>(status, out var parsed))
            statusFilter = parsed;
        return Ok(await _svc.GetAllAsync(page, pageSize, statusFilter));
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateOrderStatusRequest req)
    {
        if (!Enum.TryParse<OrderStatus>(req.Status, out var newStatus))
            return BadRequest(new { error = "無效的訂單狀態" });

        var result = await _svc.UpdateStatusAsync(id, newStatus);
        if (!result.Succeeded) return result.Error!.Contains("不存在") ? NotFound() : BadRequest(new { error = result.Error });
        return Ok();
    }
}

public record UpdateOrderStatusRequest(string Status);
