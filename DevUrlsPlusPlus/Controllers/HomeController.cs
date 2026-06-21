using Microsoft.AspNetCore.Mvc;

namespace DevUrlsPlusPlus.Controllers;

public class HomeController() : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View("Index");
    }
}