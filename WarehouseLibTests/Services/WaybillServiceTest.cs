using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;
using WarehouseLib.Data;
using WarehouseLib.Models;
using WarehouseLib.Services;

namespace WarehouseTests.Services
{
    [TestClass]
    public class WaybillServiceTests : IDisposable
    {
        private readonly WaybillService _service;
        private readonly DataContext _context;
        private bool _disposed = false;

        public WaybillServiceTests()
        {
            _context = DataContext.Instance;
            _context.Clear();
            _context.InitializeTestData();
            _service = new WaybillService();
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
        public void GenerateWaybillNumber_ShouldReturnUniqueNumber()
        {
            var productService = new ProductService();
            var testProduct = new Product
            {
                Article = "TEST_WB",
                Name = "Тестовый товар для накладной",
                Unit = "шт",
                Price = 100,
                CategoryId = 1,
                ManufacturerId = 1,
                SupplierId = 1,
                StockQuantity = 100,
                WarehouseId = 1
            };
            var addedProduct = productService.Add(testProduct);

            _service.TransferProduct(addedProduct.Id, 1, 2, 1);
            var result1 = _service.GenerateWaybillNumber();

            _service.TransferProduct(addedProduct.Id, 2, 1, 1);
            var result2 = _service.GenerateWaybillNumber();

            Assert.AreNotEqual(result1, result2);
            StringAssert.StartsWith(result1, "N-");
            StringAssert.StartsWith(result2, "N-");

            productService.Delete(addedProduct.Id);
        }

        [TestMethod]
        public void TransferProduct_WithValidData_ShouldTransferProduct()
        {
            var productService = new ProductService();
            var testProduct = new Product
            {
                Article = "TRANSFER_TEST",
                Name = "Тестовый товар",
                Unit = "шт",
                Price = 1000,
                CategoryId = 1,
                ManufacturerId = 1,
                SupplierId = 1,
                StockQuantity = 15,
                WarehouseId = 1
            };
            var addedProduct = productService.Add(testProduct);

            var result = _service.TransferProduct(addedProduct.Id, 1, 2, 1);

            Assert.IsTrue(result);
            var product = productService.GetById(addedProduct.Id);
            Assert.AreEqual(14, product.StockQuantity);

            var targetProduct = _context.Products.FirstOrDefault(p => p.Article == "TRANSFER_TEST" && p.WarehouseId == 2);
            if (targetProduct != null)
            {
                productService.Delete(targetProduct.Id);
            }
            productService.Delete(addedProduct.Id);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TransferProduct_WithInsufficientQuantity_ShouldThrowException()
        {
            _service.TransferProduct(1, 1, 2, 100);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TransferProduct_ToSameWarehouse_ShouldThrowException()
        {
            _service.TransferProduct(1, 1, 1, 1);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TransferProduct_WithNonExistentProduct_ShouldThrowException()
        {
            _service.TransferProduct(999, 1, 2, 1);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TransferProduct_WithNonExistentFromWarehouse_ShouldThrowException()
        {
            _service.TransferProduct(1, 999, 2, 1);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TransferProduct_WithNonExistentToWarehouse_ShouldThrowException()
        {
            _service.TransferProduct(1, 1, 999, 1);
        }

        [TestMethod]
        public void TransferProduct_ShouldCreateWaybill()
        {
            var productService = new ProductService();
            var testProduct = new Product
            {
                Article = "WAYBILL_TEST",
                Name = "Тестовый товар",
                Unit = "шт",
                Price = 1000,
                CategoryId = 1,
                ManufacturerId = 1,
                SupplierId = 1,
                StockQuantity = 15,
                WarehouseId = 1
            };
            var addedProduct = productService.Add(testProduct);

            int initialWaybillCount = _service.GetAll().Count;

            _service.TransferProduct(addedProduct.Id, 1, 2, 1);

            Assert.AreEqual(initialWaybillCount + 1, _service.GetAll().Count);

            var targetProduct = _context.Products.FirstOrDefault(p => p.Article == "WAYBILL_TEST" && p.WarehouseId == 2);
            if (targetProduct != null)
            {
                productService.Delete(targetProduct.Id);
            }
            productService.Delete(addedProduct.Id);
        }

        [TestMethod]
        public void GetWaybillsForProduct_ShouldReturnCorrectWaybills()
        {
            _service.TransferProduct(1, 1, 2, 1);

            var result = _service.GetWaybillsForProduct(1);

            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count > 0);
        }

        [TestMethod]
        public void GetByWarehouseId_ShouldReturnWaybillsForWarehouse()
        {
            var productService = new ProductService();

            var product1 = new Product
            {
                Article = "WAREHOUSE_WB_1",
                Name = "Тестовый товар 1",
                Unit = "шт",
                Price = 1000,
                CategoryId = 1,
                ManufacturerId = 1,
                SupplierId = 1,
                StockQuantity = 10,
                WarehouseId = 1
            };
            var addedProduct1 = productService.Add(product1);

            var product2 = new Product
            {
                Article = "WAREHOUSE_WB_2",
                Name = "Тестовый товар 2",
                Unit = "шт",
                Price = 2000,
                CategoryId = 1,
                ManufacturerId = 1,
                SupplierId = 1,
                StockQuantity = 5,
                WarehouseId = 1
            };
            var addedProduct2 = productService.Add(product2);

            _service.TransferProduct(addedProduct1.Id, 1, 2, 1);
            _service.TransferProduct(addedProduct2.Id, 1, 2, 1);

            var resultFrom = _service.GetByWarehouseId(1);
            var resultTo = _service.GetByWarehouseId(2);

            Assert.IsTrue(resultFrom.Count > 0);
            Assert.IsTrue(resultTo.Count > 0);

            var targetProduct1 = _context.Products.FirstOrDefault(p => p.Article == "WAREHOUSE_WB_1" && p.WarehouseId == 2);
            var targetProduct2 = _context.Products.FirstOrDefault(p => p.Article == "WAREHOUSE_WB_2" && p.WarehouseId == 2);

            if (targetProduct1 != null) productService.Delete(targetProduct1.Id);
            if (targetProduct2 != null) productService.Delete(targetProduct2.Id);

            productService.Delete(addedProduct1.Id);
            productService.Delete(addedProduct2.Id);
        }
    }
}