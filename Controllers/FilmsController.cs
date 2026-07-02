using Microsoft.AspNetCore.Mvc;

namespace MovieVerseMVC.Controllers
{
    public class FilmsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}