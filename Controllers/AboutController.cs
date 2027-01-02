using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Giới thiệu";
            ViewData["FullName"] = "Phạm Đình Phong";
            ViewData["Class"] = "KHMT65";
            ViewData["StudentId"] = "243630594";
            ViewData["Goal"] = "Tự xây dựng được website bán sách bằng ASP.NET Core MVC.";
            ViewData["Hobbies"] = new List<string> { "Lập trình web", "Đọc sách", "Nghe nhạc" };
            return View();
        }
    }
}