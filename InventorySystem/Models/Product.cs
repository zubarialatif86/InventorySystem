namespace InventorySystem.Models
{
    // Base class for Inheritance
    public class EntityBase
    {
        public int Id { get; set; }
    }

    public class Product : EntityBase
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; }
    }
}