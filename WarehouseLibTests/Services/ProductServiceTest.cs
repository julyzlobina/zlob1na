using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WarehouseLib.Services;
using WarehouseLib.Models;
using WarehouseLib.Data;

namespace WarehouseTests.Services
{
    [TestClass]
    public class ProductServiceTests : IDisposable
    {
        private readonly ProductService _service;
        private readonly DataContext _context;
        private bool _disposed = false;

        public ProductServiceTests()
        {
            _context = DataContext.Instance;
            _context.Clear();
            _context.InitializeTestData();
            _service = new ProductService();
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (!_disposed)
            {
                _context.Clear();
                _disposed = true;
            }
        }

        public void Dispose()
        {
            Cleanup();
            GC.SuppressFinalize(this);
        }

        [TestMethod]
        public void GetAll_ShouldReturnAllProducts()
        {
            var result = _service.GetAll();

            Assert.AreEqual(5, result.Count);
        }

        [TestMethod]
        public void GetByWarehouseId_ShouldReturnProductsForSpecificWarehouse()
        {
            var result = _service.GetByWarehouseId(1);

            Assert.AreEqual(2, result.Count);
            foreach (var p in result)
            {
                Assert.AreEqual(1, p.WarehouseId);
            }
        }

        [TestMethod]
        public void Add_WithValidData_ShouldAddProduct()
        {
            var categories = _context.Categories;
            var manufacturers = _context.Manufacturers;
            var suppliers = _context.Suppliers;
            var warehouses = _context.Warehouses;

            Assert.IsTrue(categories.Count > 0, "Нет категорий в тестовых данных");
            Assert.IsTrue(manufacturers.Count > 0, "Нет производителей в тестовых данных");
            Assert.IsTrue(suppliers.Count > 0, "Нет поставщиков в тестовых данных");
            Assert.IsTrue(warehouses.Count > 0, "Нет складов в тестовых данных");

            var newProduct = new Product
            {
                Article = "ART006",
                Name = "Новый товар",
                Unit = "шт",
                Price = 1000,
                CategoryId = categories[0].Id,
                ManufacturerId = manufacturers[0].Id,
                SupplierId = suppliers[0].Id,
                StockQuantity = 10,
                WarehouseId = warehouses[0].Id
            };

            int initialCount = _service.GetAll().Count;

            var result = _service.Add(newProduct);

            Assert.IsNotNull(result);
            Assert.AreEqual(initialCount + 1, _service.GetAll().Count);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Add_WithEmptyArticle_ShouldThrowException()
        {
            var newProduct = new Product
            {
                Article = "",
                Name = "Товар",
                Unit = "шт",
                Price = 1000,
                CategoryId = 1,
                ManufacturerId = 1,
                SupplierId = 1,
                StockQuantity = 10,
                WarehouseId = 1
            };

            _service.Add(newProduct);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Add_WithNegativePrice_ShouldThrowException()
        {
            var newProduct = new Product
            {
                Article = "ART006",
                Name = "Товар",
                Unit = "шт",
                Price = -100,
                CategoryId = 1,
                ManufacturerId = 1,
                SupplierId = 1,
                StockQuantity = 10,
                WarehouseId = 1
            };

            _service.Add(newProduct);
        }

        [TestMethod]
        public void Update_WithValidData_ShouldUpdateProduct()
        {
            var product = _service.GetById(2);
            product.Name = "Обновленное название";
            product.Price = 59999.99m;

            var result = _service.Update(product);

            Assert.AreEqual("Обновленное название", result.Name);
            Assert.AreEqual(59999.99m, result.Price);
        }

        [TestMethod]
        public void Delete_WithValidId_ShouldDeleteProduct()
        {
            var result = _service.Delete(2);

            Assert.IsTrue(result);
            Assert.AreEqual(4, _service.GetAll().Count);
        }

        [TestMethod]
        public void Search_WithValidTerm_ShouldReturnMatchingProducts()
        {
            var result = _service.Search("Galaxy");

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Смартфон Galaxy S23", result[0].Name);
        }

        [TestMethod]
        public void Search_WithEmptyTerm_ShouldReturnAllProducts()
        {
            var result = _service.Search("");

            Assert.AreEqual(5, result.Count);
        }

        [TestMethod]
        public void Validate_WithValidProduct_ReturnsTrue()
        {
            var product = new Product
            {
                Article = "TEST001",
                Name = "Тестовый товар",
                Unit = "шт",
                Price = 1000,
                CategoryId = 1,
                ManufacturerId = 1,
                SupplierId = 1,
                StockQuantity = 10,
                WarehouseId = 1
            };

            var result = _service.Validate(product, out string errorMessage);

            Assert.IsTrue(result);
            Assert.AreEqual(string.Empty, errorMessage);
        }
    }
}