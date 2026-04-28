using Microsoft.AspNetCore.Mvc;

namespace Luminos.Web.Areas.Admin.Controllers;

public class DashboardController : AdminControllerBase
{
    public IActionResult Index() => View();
}
