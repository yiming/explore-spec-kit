using Luminos.BLL.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Luminos.Web.Areas.Admin.Controllers;

[Route("api/admin/articles")]
[ApiController]
public class ArticlesApiController : AdminControllerBase
{
    private readonly IArticleService _svc;
    public ArticlesApiController(IArticleService svc) => _svc = svc;

    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] int page = 1, [FromQuery] int pageSize = 20) =>
        Ok(await _svc.GetPagedAsync(page, pageSize, publishedOnly: false));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var a = await _svc.GetByIdAsync(id);
        return a is null ? NotFound() : Ok(a);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateArticleRequest req)
    {
        var authorId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var (result, id) = await _svc.CreateAsync(req, authorId);
        if (!result.Succeeded) return result.Error!.Contains("已存在") ? Conflict(new { error = result.Error }) : BadRequest(new { error = result.Error });
        return StatusCode(201, new { id });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateArticleRequest req)
    {
        var result = await _svc.UpdateAsync(id, req);
        if (!result.Succeeded) return result.Error!.Contains("不存在") ? NotFound() : Conflict(new { error = result.Error });
        return Ok();
    }

    [HttpPatch("{id}/publish")]
    public async Task<IActionResult> TogglePublish(int id, [FromBody] PublishRequest req)
    {
        var result = await _svc.TogglePublishAsync(id, req.IsPublished);
        return result.Succeeded ? Ok() : NotFound();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _svc.DeleteAsync(id);
        return result.Succeeded ? NoContent() : NotFound();
    }
}

public record PublishRequest(bool IsPublished);
