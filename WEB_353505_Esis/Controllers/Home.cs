using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WEB_353505_Esis.Controllers
{
    public class ListDemo
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class Home : Controller
    {
        public IActionResult Index()
        {
            var items = new List<ListDemo>
        {
            new ListDemo { Id = 1, Name = "Элемент 1" },
            new ListDemo { Id = 2, Name = "Элемент 2" }
        };

            var selectList = new SelectList(items, "Id", "Name");
            return View(selectList);
        }

    }

}
