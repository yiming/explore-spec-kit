using Luminos.BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace Luminos.Web.Areas.Admin.Controllers;

[Route("api/admin/products")]
[ApiController]
public class ProductsApiController : AdminControllerBase
{
    private readonly IProductService _svc;
    public ProductsApiController(IProductService svc) => _svc = svc;

    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] int page = 1, [FromQuery] int pageSize = 20) =>
        Ok(await _svc.GetPagedAsync(page, pageSize, activeOnly: false));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var p = await _svc.GetByIdAsync(id);
        return p is null ? NotFound() : Ok(p);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest req)
    {
        var (result, id) = await _svc.CreateAsync(req);
        if (!result.Succeeded) return result.Error!.Contains("已存在") ? Conflict(new { error = result.Error }) : BadRequest(new { error = result.Error });
        return StatusCode(201, new { id });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateProductRequest req)
    {
        var result = await _svc.UpdateAsync(id, req);
        if (!result.Succeeded) return result.Error!.Contains("不存在") ? NotFound() : Conflict(new { error = result.Error });
        return Ok();
    }

    [HttpPatch("{id}/toggle")]
    public async Task<IActionResult> Toggle(int id)
    {
        var result = await _svc.ToggleActiveAsync(id);
        return result.Succeeded ? Ok() : NotFound();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _svc.DeleteAsync(id);
        return result.Succeeded ? NoContent() : NotFound();
    }
}
