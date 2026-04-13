using Microsoft.AspNetCore.Mvc;

namespace net_app.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
