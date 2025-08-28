using Microsoft.AspNetCore.Mvc;

namespace thvoicontroller.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Detail(int id)
        {
            var product = new
            {
                Id = id,
                Name = "Sản phẩm " + id,
               Price = 100000 * id,
                Description = "Mô tả của sản phẩm " + id
            };

            ViewBag.Product = product;

            
            return View();
        }
    }
}
