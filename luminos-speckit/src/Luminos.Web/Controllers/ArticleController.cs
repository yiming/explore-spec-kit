using Luminos.BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace Luminos.Web.Controllers;

public class ArticleController : Controller
{
    private readonly IArticleService _articleService;
    private const int PageSize = 10;

    public ArticleController(IArticleService articleService) => _articleService = articleService;

    [HttpGet("/articles")]
    public async Task<IActionResult> Index([FromQuery] int page = 1, [FromQuery] string? category = null)
    {
        var result = await _articleService.GetPagedAsync(page, PageSize, category, publishedOnly: true);

        if (result.TotalPages > 0 && page > result.TotalPages)
            return RedirectToAction(nameof(Index), new { page = result.TotalPages, category });

        ViewBag.Category = category;
        return View(result);
    }

    [HttpGet("/articles/{slug}")]
    public async Task<IActionResult> Detail(string slug)
    {
        var article = await _articleService.GetBySlugAsync(slug, publishedOnly: true);
        if (article is null) return NotFound();
        return View(article);
    }
}
