using Luminos.BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace Luminos.Web.Areas.Admin.Controllers;

public class DashboardController : AdminControllerBase
{
    private readonly IProductService _productService;
    private readonly IOrderService _orderService;

    public DashboardController(IProductService productService, IOrderService orderService)
    {
        _productService = productService;
        _orderService = orderService;
    }

    public async Task<IActionResult> Index()
    {
        var allProducts = await _productService.GetPagedAsync(1, int.MaxValue, activeOnly: false);
        var allOrders = await _orderService.GetAllAsync(1, int.MaxValue);
        var activeProducts = await _productService.GetPagedAsync(1, int.MaxValue, activeOnly: true);

        ViewBag.TotalOrders = allOrders.TotalCount;
        ViewBag.TotalProducts = allProducts.TotalCount;
        ViewBag.ActiveProducts = activeProducts.TotalCount;

        return View();
    }
}
