using Luminos.BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace Luminos.Web.Areas.Admin.Controllers;

[Route("api/admin/categories")]
[ApiController]
public class CategoriesApiController : AdminControllerBase
{
    private readonly ICategoryService _svc;
    public CategoriesApiController(ICategoryService svc) => _svc = svc;

    [HttpGet]
    public async Task<IActionResult> GetTree() =>
        Ok(await _svc.GetTreeAsync());

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CategoryRequest req)
    {
        var result = await _svc.CreateAsync(req.Name, req.Slug, req.ParentId, req.SortOrder);
        return result.Succeeded ? StatusCode(201) : Conflict(new { error = result.Error });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CategoryRequest req)
    {
        var result = await _svc.UpdateAsync(id, req.Name, req.Slug, req.ParentId, req.SortOrder);
        if (!result.Succeeded) return result.Error!.Contains("不存在") ? NotFound() : Conflict(new { error = result.Error });
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _svc.DeleteAsync(id);
        if (!result.Succeeded) return result.Error!.Contains("不存在") ? NotFound() : Conflict(new { error = result.Error });
        return NoContent();
    }
}

public record CategoryRequest(string Name, string Slug, int? ParentId, int SortOrder);
