using Microsoft.AspNetCore.Mvc;

namespace Lab1_Html.Components
{
    public class CartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}