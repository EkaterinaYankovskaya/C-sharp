using Microsoft.AspNetCore.Mvc;

namespace Lab1_Html.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult UserProducts()
        {
            return View();
        }
    }
}