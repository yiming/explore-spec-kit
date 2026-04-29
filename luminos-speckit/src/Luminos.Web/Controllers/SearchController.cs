using Luminos.BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace Luminos.Web.Controllers;

public class SearchController : Controller
{
    private readonly ISearchService _searchService;
    public SearchController(ISearchService searchService) => _searchService = searchService;

    [HttpGet("/search")]
    public async Task<IActionResult> Index([FromQuery] string? q)
    {
        if (string.IsNullOrWhiteSpace(q)) return RedirectToAction("Index", "Home");
        var result = await _searchService.SearchAsync(q);
        return View(result);
    }
}
