using Microsoft.AspNetCore.Mvc;
using ShopHomework.Models;

namespace ShopHomework.Controllers
{
    public class ShopsController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Result(Shop shop)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", shop);
            }

            return View(shop);
        }
    }
}