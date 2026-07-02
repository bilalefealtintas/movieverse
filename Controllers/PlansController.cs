using Microsoft.AspNetCore.Mvc;

namespace MovieVerseMVC.Controllers
{
    public class PlansController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}