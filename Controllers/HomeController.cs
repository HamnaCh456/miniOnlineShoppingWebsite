using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StateManagement.Models;

namespace StateManagement.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        string data = "You visited first time";
        //for cookies the condition :HttpContext.Request.Cookies.ContainsKey("first_visit")
        if (HttpContext.Session.Keys.Contains("first_visit"))
        {
            // string? firstVistedDateTime = HttpContext.Request.Cookies["first_visit"];
            string? firstVistedDateTime = HttpContext.Session.GetString("first_visit");
            data = "Welcome back " + firstVistedDateTime;
        }
        else
        {
            CookieOptions option = new CookieOptions();//by default the expirey time of cookie was witht the end of the session but by adding the expiry time of 2 days it will remain store for 2 days
            option.Expires = System.DateTime.Now.AddDays(2);
            //HttpContext.Response.Cookies.Append("first_visit", System.DateTime.Now.ToString(),option);
            HttpContext.Session.SetString("first_visit", System.DateTime.Now.ToString());
            //when you created session you will notice that in cookies you will have a session id ,a unique session id is assigned to each user for his identification beacsause multiple sessions are created on the server side
        }
        
        return View("index",data);
    }

    public IActionResult Remove()
    {
        //HttpContext.Response.Cookies.Delete("first_visit");//when you will go on remove route the cookie will automatically be deleted
        HttpContext.Session.Remove("first_visit");
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
