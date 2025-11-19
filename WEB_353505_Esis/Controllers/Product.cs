using Microsoft.AspNetCore.Mvc;

namespace WEB_353505_Esis.Controllers
{
    public class Product : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
