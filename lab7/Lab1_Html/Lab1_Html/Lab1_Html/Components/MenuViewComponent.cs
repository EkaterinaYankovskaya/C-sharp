using Lab1_Html.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Lab1_Html.Components
{
    public class MenuViewComponent : ViewComponent
    {
        private readonly List<MenuItem> _menuItems = new List<MenuItem>
        {
            new MenuItem { Controller = "Home", Action = "Index", Text = "Lab 2" },
            new MenuItem { Controller = "Product", Action = "Index", Text = "Каталог" },
            new MenuItem { IsPage = true, Area = "Admin", Page = "/Index", Text = "Администрирование" }
        };

        public IViewComponentResult Invoke()
        {
            var controller = ViewContext.RouteData.Values["controller"]?.ToString();
            var page = ViewContext.RouteData.Values["page"]?.ToString();
            var area = ViewContext.RouteData.Values["area"]?.ToString();

            var isAdmin = (User as ClaimsPrincipal)?.IsInRole("Admin") == true;

            var items = _menuItems
                .Where(item => !(item.IsPage && string.Equals(item.Area, "Admin", StringComparison.OrdinalIgnoreCase)) || isAdmin)
                .ToList();

            foreach (var item in items)
            {
                if (item.IsPage)
                {
                    var matchArea = string.IsNullOrEmpty(item.Area) ||
                        string.Equals(area, item.Area, StringComparison.OrdinalIgnoreCase);

                    var matchPage = string.IsNullOrEmpty(item.Page) ||
                        string.Equals(page, item.Page, StringComparison.OrdinalIgnoreCase);

                    item.Active = (matchArea && matchPage) ? "active" : "";
                }
                else
                {
                    var matchController = !string.IsNullOrEmpty(item.Controller) &&
                        string.Equals(controller, item.Controller, StringComparison.OrdinalIgnoreCase);

                    item.Active = matchController ? "active" : "";
                }
            }

            return View(items);
        }
    }
}