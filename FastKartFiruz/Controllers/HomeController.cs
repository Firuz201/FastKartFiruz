using Microsoft.AspNetCore.Mvc;

namespace FastKartFiruz.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
