using Microsoft.AspNetCore.Mvc;

namespace ShopHomework.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}