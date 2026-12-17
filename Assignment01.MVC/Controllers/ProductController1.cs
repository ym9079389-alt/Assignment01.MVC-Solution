using Microsoft.AspNetCore.Mvc;

namespace Assignment01.MVC.Controllers
{
    public class ProductController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        private static readonly List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Quantity = 10 },
            new Product { Id = 2, Name = "Phone", Quantity = 20 },
            new Product { Id = 3, Name = "Keyboard", Quantity = 30 }
        };

        public IActionResult Search(int Id, int anotherId)
        {
            return Json(new { Id, anotherId });
        }

        public string GetString()
        {
            return "Hello";
        }

        public JsonResult GetProducts()
        {
            return Json(new Product[] {
                new Product{ Id = 1, Name = "Laptop", Quantity = 10 },
                new Product { Id = 2, Name = "Phone", Quantity = 20 },
                new Product { Id = 3, Name = "Keyboard", Quantity = 30 }
            });
        }

        

        public IActionResult GetProductById(int id)
        {
            if (id <= 0)
                return BadRequest();
            else if (id > 10)
                return NotFound();
            else
                return Ok(products.FirstOrDefault(p => p.Id == id));
        }
    }
}
