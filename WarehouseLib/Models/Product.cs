namespace WarehouseLib.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Article { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public int ManufacturerId { get; set; }
        public int SupplierId { get; set; }
        public decimal DiscountPercent { get; set; }
        public int StockQuantity { get; set; }
        public string Description { get; set; }
        public string PhotoPath { get; set; }
        public int WarehouseId { get; set; }

        public string SupplierName { get; set; }

        public Category Category { get; set; }
        public Manufacturer Manufacturer { get; set; }
        public Supplier Supplier { get; set; }
        public Warehouse Warehouse { get; set; }

        public Product()
        {
            Article = "";
            Name = "";
            Unit = "";
            Description = "";
            PhotoPath = "";
            SupplierName = "";
            Category = null;
            Manufacturer = null;
            Supplier = null;
            Warehouse = null;
        }
    }
}