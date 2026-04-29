using Luminos.BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace Luminos.Web.Controllers;

public class ProductController : Controller
{
    private readonly IProductService _productService;
    private const int PageSize = 12;

    public ProductController(IProductService productService) => _productService = productService;

    [HttpGet("/products")]
    public async Task<IActionResult> Index([FromQuery] int page = 1, [FromQuery] string? category = null, [FromQuery] string? sort = null)
    {
        var result = await _productService.GetPagedAsync(page, PageSize, category, sort, activeOnly: true);

        if (result.TotalPages > 0 && page > result.TotalPages)
            return RedirectToAction(nameof(Index), new { page = result.TotalPages, category, sort });

        ViewBag.Category = category;
        ViewBag.Sort = sort;
        return View(result);
    }

    [HttpGet("/products/{slug}")]
    public async Task<IActionResult> Detail(string slug)
    {
        var product = await _productService.GetBySlugAsync(slug, activeOnly: true);
        if (product is null) return NotFound();
        return View(product);
    }
}
