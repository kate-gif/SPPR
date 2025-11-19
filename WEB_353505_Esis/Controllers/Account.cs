using Microsoft.AspNetCore.Mvc;

namespace WEB_353505_Esis.Controllers
{
    public class Account : Controller
    {
        public IActionResult LogOut()
        {
            return View();
        }
    }
}
