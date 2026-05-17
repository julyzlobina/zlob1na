using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using WarehouseLib.Models;

namespace WarehouseLib.Data
{
    public class DataContext
    {
        private static DataContext _instance;
        private static readonly object _lock = new object();

        public static DataContext Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new DataContext();
                        }
                    }
                }
                return _instance;
            }
        }

        public List<Organization> Organizations { get; private set; }
        public List<Warehouse> Warehouses { get; private set; }
        public List<Product> Products { get; private set; }
        public List<Category> Categories { get; private set; }
        public List<Manufacturer> Manufacturers { get; private set; }
        public List<Supplier> Suppliers { get; private set; }
        public List<Waybill> Waybills { get; private set; }

        private DataContext()
        {
            Organizations = new List<Organization>();
            Warehouses = new List<Warehouse>();
            Products = new List<Product>();
            Categories = new List<Category>();
            Manufacturers = new List<Manufacturer>();
            Suppliers = new List<Supplier>();
            Waybills = new List<Waybill>();
        }

        public void InitializeTestData()
        {
            // Категории
            Categories.Add(new Category { Id = 1, Name = "Электроника" });
            Categories.Add(new Category { Id = 2, Name = "Одежда" });
            Categories.Add(new Category { Id = 3, Name = "Продукты питания" });
            Categories.Add(new Category { Id = 4, Name = "Книги" });
            Categories.Add(new Category { Id = 5, Name = "Мебель" });

            // Производители
            Manufacturers.Add(new Manufacturer { Id = 1, Name = "Samsung" });
            Manufacturers.Add(new Manufacturer { Id = 2, Name = "Книголюб" });
            Manufacturers.Add(new Manufacturer { Id = 3, Name = "Nike" });
            Manufacturers.Add(new Manufacturer { Id = 4, Name = "Пятерочка" });
            Manufacturers.Add(new Manufacturer { Id = 5, Name = "IKEA" });

            // Поставщики
            Suppliers.Add(new Supplier { Id = 1, Name = "ООО 'Поставка'" });
            Suppliers.Add(new Supplier { Id = 2, Name = "ИП Пирагова" });
            Suppliers.Add(new Supplier { Id = 3, Name = "ООО 'Сервисовод'" });
            Suppliers.Add(new Supplier { Id = 4, Name = "ЗАО 'Мебелёво'" });

            // Организации
            Organizations.Add(new Organization { Id = 1, OrgName = "ООО 'Улитка'" });
            Organizations.Add(new Organization { Id = 2, OrgName = "ИП Властелин" });
            Organizations.Add(new Organization { Id = 3, OrgName = "ЗАО 'Красная ягодка'" });

            // Склады
            Warehouses.Add(new Warehouse { Id = 1, WhName = "Склад №1", WhAddress = "ул. Ленина, 1", OrgId = 1 });
            Warehouses.Add(new Warehouse { Id = 2, WhName = "Склад №2", WhAddress = "ул. Пушкина, 10", OrgId = 1 });
            Warehouses.Add(new Warehouse { Id = 3, WhName = "Склад №1", WhAddress = "ул. Мира, 5", OrgId = 2 });
            Warehouses.Add(new Warehouse { Id = 4, WhName = "Склад №1", WhAddress = "б/р. Гагарина, 15", OrgId = 3 });

            // Товары
            var product1 = new Product
            {
                Id = 1,
                Article = "001",
                Name = "Смартфон Galaxy S23",
                Unit = "шт",
                Price = 49999.99m,
                CategoryId = 1,
                ManufacturerId = 1,
                SupplierId = 1,
                DiscountPercent = 10,
                StockQuantity = 15,
                WarehouseId = 1
            };
            Products.Add(product1);

            var product2 = new Product
            {
                Id = 2,
                Article = "002",
                Name = "iPhone 14",
                Unit = "шт",
                Price = 69999.99m,
                CategoryId = 1,
                ManufacturerId = 2,
                SupplierId = 1,
                DiscountPercent = 5,
                StockQuantity = 10,
                WarehouseId = 1
            };
            Products.Add(product2);

            var product3 = new Product
            {
                Id = 3,
                Article = "003",
                Name = "Кроссовк",
                Unit = "пары",
                Price = 8999.99m,
                CategoryId = 2,
                ManufacturerId = 3,
                SupplierId = 2,
                DiscountPercent = 15,
                StockQuantity = 25,
                WarehouseId = 2
            };
            Products.Add(product3);

            var product4 = new Product
            {
                Id = 4,
                Article = "004",
                Name = "Книга 'Мастер и Маргарита'",
                Unit = "шт",
                Price = 599.99m,
                CategoryId = 4,
                ManufacturerId = 4,
                SupplierId = 3,
                DiscountPercent = 0,
                StockQuantity = 50,
                WarehouseId = 2
            };
            Products.Add(product4);

            var product5 = new Product
            {
                Id = 5,
                Article = "005",
                Name = "Стул офисный",
                Unit = "шт",
                Price = 4999.99m,
                CategoryId = 5,
                ManufacturerId = 5,
                SupplierId = 4,
                DiscountPercent = 20,
                StockQuantity = 8,
                WarehouseId = 3
            };
            Products.Add(product5);

            // Устанавливаем связи
            foreach (var warehouse in Warehouses)
            {
                warehouse.Products = Products.FindAll(p => p.WarehouseId == warehouse.Id);
                warehouse.Organization = Organizations.Find(o => o.Id == warehouse.OrgId);
            }

            foreach (var product in Products)
            {
                product.Warehouse = Warehouses.Find(w => w.Id == product.WarehouseId);
                product.Category = Categories.Find(c => c.Id == product.CategoryId);
                product.Manufacturer = Manufacturers.Find(m => m.Id == product.ManufacturerId);
                product.Supplier = Suppliers.Find(s => s.Id == product.SupplierId);
                product.SupplierName = product.Supplier != null ? product.Supplier.Name : "";
            }

            foreach (var org in Organizations)
            {
                org.Warehouses = new ObservableCollection<Warehouse>(
                    Warehouses.FindAll(w => w.OrgId == org.Id));
            }
        }

        public void Clear()
        {
            Organizations.Clear();
            Warehouses.Clear();
            Products.Clear();
            Categories.Clear();
            Manufacturers.Clear();
            Suppliers.Clear();
            Waybills.Clear();
        }
    }
}