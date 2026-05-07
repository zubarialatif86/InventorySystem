using System.Text.Json;
using InventorySystem.Models;

namespace InventorySystem.Services
{
    public class JsonDataService
    {
        private readonly string _filePath = "Data/inventory.json";

        public JsonDataService()
        {
            if (!Directory.Exists("Data")) Directory.CreateDirectory("Data");
        }

        public List<Product> GetAllProducts()
        {
            if (!File.Exists(_filePath)) return new List<Product>();
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<Product>>(json) ?? new List<Product>();
        }

        public void SaveProducts(List<Product> products)
        {
            var json = JsonSerializer.Serialize(products);
            File.WriteAllText(_filePath, json);
        }

        public void DeleteProduct(int id)
        {
            var products = GetAllProducts();
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                products.Remove(product);
                SaveProducts(products);
            }
        }

        public void UpdateProduct(Product updatedProduct)
        {
            var products = GetAllProducts();
            var index = products.FindIndex(p => p.Id == updatedProduct.Id);
            if (index != -1)
            {
                products[index] = updatedProduct;
                SaveProducts(products);
            }
        }
    }
}