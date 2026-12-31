using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers;

public class HelloController : Controller
{
    // GET: /Hello
    public IActionResult Index()
    {
        return Content("Đây là Action Index của HelloController");
    }

    // GET: /Hello/Welcome?name=An&count=3
    public IActionResult Welcome(string name = "bạn", int count = 1)
    {
        ViewData["Name"] = name;
        ViewData["Count"] = count;
        return View();
    }
}