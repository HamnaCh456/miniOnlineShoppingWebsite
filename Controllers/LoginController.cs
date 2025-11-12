using Microsoft.AspNetCore.Mvc;
using StateManagement.Models;

namespace StateManagement.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            string? email = HttpContext.Session.GetString("email");
            ViewBag.email = email;
            // also expose a UserName property expected by the view
            ViewBag.UserName = string.IsNullOrEmpty(email) ? "guest" : email;
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(User user)
        {
         // Save data in session
            HttpContext.Session.SetString("email",user.email);
            HttpContext.Session.SetString("password",user.password);
            return RedirectToAction("Index");
        }

        public IActionResult Logout()
        {
            // Clear session and cookies
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
