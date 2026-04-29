using Luminos.BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace Luminos.Web.Areas.Admin.Controllers;

[Route("api/admin/products/{productId}/images")]
[ApiController]
public class ProductImagesApiController : AdminControllerBase
{
    private readonly IImageService _svc;
    public ProductImagesApiController(IImageService svc) => _svc = svc;

    [HttpGet]
    public async Task<IActionResult> GetImages(int productId) =>
        Ok(await _svc.GetByProductIdAsync(productId));

    [HttpPost]
    public async Task<IActionResult> Upload(int productId, IFormFile file)
    {
        var (result, path) = await _svc.UploadAsync(file, productId);
        if (!result.Succeeded) return result.Error!.Contains("最多") ? Conflict(new { error = result.Error }) : BadRequest(new { error = result.Error });
        return StatusCode(201, new { imagePath = path });
    }

    [HttpDelete("{imageId}")]
    public async Task<IActionResult> Delete(int productId, int imageId)
    {
        var result = await _svc.DeleteAsync(imageId);
        if (!result.Succeeded) return result.Error!.Contains("至少") ? Conflict(new { error = result.Error }) : NotFound();
        return NoContent();
    }

    [HttpPut("reorder")]
    public async Task<IActionResult> Reorder(int productId, [FromBody] List<ImageReorderItem> items)
    {
        await _svc.ReorderAsync(items);
        return Ok();
    }
}
