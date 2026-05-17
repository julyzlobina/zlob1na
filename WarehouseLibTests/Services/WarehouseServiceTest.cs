using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WarehouseLib.Services;
using WarehouseLib.Models;
using WarehouseLib.Data;

namespace WarehouseTests.Services
{
    [TestClass]
    public class WarehouseServiceTests : IDisposable
    {
        private readonly WarehouseService _service;
        private readonly DataContext _context;
        private bool _disposed = false;

        public WarehouseServiceTests()
        {
            _context = DataContext.Instance;
            _context.Clear();
            _context.InitializeTestData();
            _service = new WarehouseService();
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
        public void GetAll_ShouldReturnAllWarehouses()
        {
            var result = _service.GetAll();

            Assert.AreEqual(4, result.Count);
        }

        [TestMethod]
        public void GetByOrganizationId_ShouldReturnWarehousesForSpecificOrg()
        {
            var result = _service.GetByOrganizationId(1);

            Assert.AreEqual(2, result.Count);
            foreach (var w in result)
            {
                Assert.AreEqual(1, w.OrgId);
            }
        }

        [TestMethod]
        public void Add_WithValidData_ShouldAddWarehouse()
        {
            var newWarehouse = new Warehouse
            {
                WhName = "Новый склад",
                WhAddress = "Новый адрес",
                OrgId = 1
            };

            int initialCount = _service.GetAll().Count;

            var result = _service.Add(newWarehouse);

            Assert.IsNotNull(result);
            Assert.AreEqual(initialCount + 1, _service.GetAll().Count);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Add_WithEmptyName_ShouldThrowException()
        {
            var newWarehouse = new Warehouse
            {
                WhName = "",
                WhAddress = "Адрес",
                OrgId = 1
            };

            _service.Add(newWarehouse);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Add_WithInvalidOrgId_ShouldThrowException()
        {
            var newWarehouse = new Warehouse
            {
                WhName = "Новый склад",
                WhAddress = "Адрес",
                OrgId = 999
            };

            _service.Add(newWarehouse);
        }

        [TestMethod]
        public void Update_WithValidData_ShouldUpdateWarehouse()
        {
            var warehouse = _service.GetById(1);
            warehouse.WhName = "Обновленный склад";

            var result = _service.Update(warehouse);

            Assert.AreEqual("Обновленный склад", result.WhName);
        }

        [TestMethod]
        public void Delete_WithValidId_ShouldDeleteWarehouse()
        {
            var result = _service.Delete(4);

            Assert.IsTrue(result);
            Assert.AreEqual(3, _service.GetAll().Count);
        }

        [TestMethod]
        public void Delete_WarehouseWithProducts_ShouldThrowException()
        {
            var testWarehouse = new Warehouse
            {
                WhName = "Тестовый склад",
                WhAddress = "Тестовый адрес",
                OrgId = 1
            };
            var addedWarehouse = _service.Add(testWarehouse);

            var productService = new ProductService();
            var testProduct = new Product
            {
                Article = "TEST001",
                Name = "Тестовый товар",
                Unit = "шт",
                Price = 100,
                CategoryId = 1,
                ManufacturerId = 1,
                SupplierId = 1,
                StockQuantity = 10,
                WarehouseId = addedWarehouse.Id
            };
            productService.Add(testProduct);

            Assert.ThrowsException<InvalidOperationException>(() =>
            {
                _service.Delete(addedWarehouse.Id);
            });

            productService.Delete(testProduct.Id);
            _service.Delete(addedWarehouse.Id);
        }

        [TestMethod]
        public void Validate_WithValidWarehouse_ReturnsTrue()
        {
            var warehouse = new Warehouse
            {
                WhName = "Тестовый склад",
                WhAddress = "Тестовый адрес",
                OrgId = 1
            };

            var result = _service.Validate(warehouse, out string errorMessage);

            Assert.IsTrue(result);
            Assert.AreEqual(string.Empty, errorMessage);
        }
    }
}