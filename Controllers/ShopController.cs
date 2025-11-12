using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using StateManagement.Models;

namespace StateManagement.Controllers
{
    public class ShopController : Controller
    {
         public IActionResult Index()
         {
            List<Product> products = new List<Product>{
               new Product { name = "Laptop", price = 5000 },
               new Product { name = "SmartPhone", price = 2000 },
               new Product { name="AirPods" ,price=1500}
            };
            
               return View(products);
         }

        public IActionResult AddToCart(Product p)
      {
         List<Product> cartItems = new List<Product>();
         CookieOptions option = new CookieOptions();
         option.Expires = System.DateTime.Now.AddDays(2);
         if (HttpContext.Request.Cookies.ContainsKey("UpdateCart"))
         {
            
            var existingProducts = HttpContext.Request.Cookies["UpdateCart"];
            cartItems = JsonSerializer.Deserialize<List<Product>>(existingProducts);

         }
         cartItems.Add(p);   
         HttpContext.Response.Cookies.Append("UpdateCart", JsonSerializer.Serialize(cartItems), option);
         return RedirectToAction("Index");
        }

   
        public IActionResult Cart()
      {

         var existingProducts = HttpContext.Request.Cookies["UpdateCart"];
         if (string.IsNullOrEmpty(existingProducts))
         {
            return View(new List<Product>());
         }
         List<Product> cartItems = JsonSerializer.Deserialize<List<Product>>(existingProducts);
         return View(cartItems);
      
         
      }

        public IActionResult ClearCart()
        {
         if (HttpContext.Request.Cookies.ContainsKey("UpdateCart"))
         {
            HttpContext.Response.Cookies.Delete("UpdateCart");

         }
         return RedirectToAction("Cart");
        }
    }
}
