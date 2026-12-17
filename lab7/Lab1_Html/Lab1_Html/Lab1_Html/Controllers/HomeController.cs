using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Lab1_Html.Controllers
{
    public class HomeController : Controller
    {
        private readonly List<ListDemo> _items;

        public HomeController()
        {
            _items = new List<ListDemo>
            {
                new ListDemo { ListItemValue = 1, ListItemText = "Item 1" },
                new ListDemo { ListItemValue = 2, ListItemText = "Item 2" },
                new ListDemo { ListItemValue = 3, ListItemText = "Item 3" }
            };
        }

        public IActionResult Index()
        {
            ViewData["Text"] = "Лабораторная работа 2";
            ViewData["Lst"] = new SelectList(_items, "ListItemValue", "ListItemText");
            return View();
        }

        [Authorize(Roles = "Admin")]
        public IActionResult AdminCheck()
        {
            return Content("Доступ разрешён: вы вошли как администратор.");
        }
    }

    public class ListDemo
    {
        public int ListItemValue { get; set; }
        public string ListItemText { get; set; } = string.Empty;
    }
}