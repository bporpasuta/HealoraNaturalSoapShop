using Microsoft.AspNetCore.Mvc;
using HealoraNaturalSoapShop.Data;

namespace HealoraNaturalSoapShop.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var products = _context.Products.ToList();

            return View(products);
        }
    }
}
