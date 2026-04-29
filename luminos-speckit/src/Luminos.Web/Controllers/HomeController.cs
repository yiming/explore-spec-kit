using System.Diagnostics;
using Luminos.BLL.Services;
using Luminos.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Luminos.Web.Controllers;

public class HomeController : Controller
{
    private readonly IArticleService _articleService;
    private readonly IProductService _productService;

    public HomeController(IArticleService articleService, IProductService productService)
    {
        _articleService = articleService;
        _productService = productService;
    }

    public async Task<IActionResult> Index()
    {
        var articles = await _articleService.GetPagedAsync(1, 3, publishedOnly: true);
        var products = await _productService.GetPagedAsync(1, 6, activeOnly: true);
        ViewBag.Articles = articles.Items;
        ViewBag.Products = products.Items;
        return View();
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
