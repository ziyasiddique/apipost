using apipost.Data;
using apipost.Models;
using Microsoft.AspNetCore.Mvc;

namespace apipost.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _dbContext;

        public ProductController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public IActionResult Index()
        {
            var products = _dbContext.Products.ToList();
            return View(products);
        }

        public IActionResult AddProduct()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddProduct(Product product)
        {
            if (ModelState.IsValid)
            {
                _dbContext.Products.Add(product);
                _dbContext.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(product);
        }

        [HttpGet]
        public IActionResult UpdateProduct(int id)
        {
            var existing = _dbContext.Products.Find(id);
            return View(existing);
        }

        [HttpPost]
        public IActionResult UpdateProduct(int id, Product product)
        {
            if (id != product.Id)
            {
                return BadRequest();
            }
            if (ModelState.IsValid)
            {
                var existing = _dbContext.Products.Find(id);
                if (existing != null)
                {
                    existing.Name = product.Name;
                    existing.Price = product.Price;
                    existing.Description = product.Description;
                    _dbContext.SaveChanges();
                    return RedirectToAction("Index");
                }
                return NotFound();
            }
            return View(product);
        }

        [HttpGet]
        public IActionResult DeleteProduct(int id)
        {
            var existing = _dbContext.Products.Find(id);
            if (existing != null)
            {
                existing.Name = existing.Name;
                existing.Price = existing.Price;
                existing.Description = existing.Description;

            }
                return View(existing);
        }

        [HttpPost, ActionName("DeleteProduct")]
        public IActionResult DeleteProductConfirmed(int id)
        {
            var existing = _dbContext.Products.Find(id);
            if (existing != null)
            {
                _dbContext.Products.Remove(existing);
                _dbContext.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}

