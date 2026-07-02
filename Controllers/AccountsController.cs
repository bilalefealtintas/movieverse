using Microsoft.AspNetCore.Mvc;
using MovieVerseMVC.Data;
using MovieVerseMVC.Models;
using System.Linq;

namespace MovieVerseMVC.Controllers
{
    public class AccountsController : Controller
    {
        private readonly MovieDbContext _context;

        public AccountsController(MovieDbContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(string email, string password)
        {
            var userExists = _context.Users.Any(x => x.Email == email);

            if (userExists)
            {
                ViewBag.Error = "Bu e-posta zaten kayıtlı.";
                return View();
            }

            User user = new User
            {
                Email = email,
                Password = password,
                Username = email
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _context.Users
                .FirstOrDefault(x =>
                    x.Email == email &&
                    x.Password == password);

            if (user == null)
            {
                ViewBag.Error = "E-posta veya şifre hatalı.";
                return View();
            }

            HttpContext.Session.SetString("UserEmail", user.Email);

            return RedirectToAction("CreateSession", new { email = user.Email });
        }
        public IActionResult CreateSession(string email)
        {
            ViewBag.Email = email;
            return View();
        }
    }
}