using Microsoft.AspNetCore.Mvc;
namespace WebApplication1.Controllers
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class ProductController : Controller
    {
        [HttpGet] 
        public ContentResult Index()
        {
            return Content("<h1>Hello From Index</h1>", "text/html");
            }
            [HttpGet]
            public JsonResult GetProducts()
            {
                var products = new List<Product>()
            {
                new Product { Id = 10, Name = "Laptop" },
                new Product { Id = 20, Name = "Mobile" }
            };
                return Json(products);
            }

            // 4) BadRequest / Redirect / NotFound / Json
            [HttpGet]
            public IActionResult GetProductById(int id)
            {
                if (id < 0)
                    return BadRequest();
                else if (id == 0)
                    return RedirectToAction(nameof(Index));
                else if (id < 10)
                    return NotFound();
                else
                    return Json(new Product() { Id = id, Name = "Laptop" });
            }

            // 5) RedirectResult
            [HttpGet]
            public IActionResult RedirectToLink()
            {
                return Redirect("https://learn.microsoft.com/en-us/aspnet/mvc/overview/older-versions-1/controllers-and-routing/creating-an-action-cs"); // (inferred: الرابط مقصوص في الفيديو)
            }

            // 6) FileResult
            public IActionResult FileAction()
            {
                var fileBytes = System.IO.File.ReadAllBytes("wwwroot/files/LINQAssignment.pdf");
                return File(fileBytes, "application/pdf", "TestFile.pdf");
            }
    }
}   