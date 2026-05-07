using Microsoft.AspNetCore.Mvc;
using InventorySystem.Models;
using InventorySystem.Services;

namespace InventorySystem.Controllers
{
    public class ProductController : Controller
    {
        private readonly JsonDataService _service = new JsonDataService();

        public IActionResult Index()
        {
            return View(_service.GetAllProducts());
        }

        [HttpPost]
        public IActionResult Create(Product p)
        {
            var products = _service.GetAllProducts();
            p.Id = products.Count > 0 ? products.Max(x => x.Id) + 1 : 1;
            products.Add(p);
            _service.SaveProducts(products);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            _service.DeleteProduct(id);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Edit(Product p)
        {
            _service.UpdateProduct(p);
            return RedirectToAction("Index");
        }
    }
}