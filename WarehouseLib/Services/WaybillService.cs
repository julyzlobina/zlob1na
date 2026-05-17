using System;
using System.Collections.Generic;
using System.Linq;
using WarehouseLib.Data;
using WarehouseLib.Models;

namespace WarehouseLib.Services
{
    public class WaybillService : IWaybillService
    {
        private readonly DataContext _context;
        private readonly IProductService _productService;

        public WaybillService()
        {
            _context = DataContext.Instance;
            _productService = new ProductService();
        }

        public List<Waybill> GetAll()
        {
            return _context.Waybills.ToList();
        }

        public List<Waybill> GetByWarehouseId(int warehouseId)
        {
            return _context.Waybills.Where(w =>
                w.FromWarehouseId == warehouseId ||
                w.ToWarehouseId == warehouseId).ToList();
        }

        public Waybill Add(Waybill waybill)
        {
            int newId = _context.Waybills.Any()
                ? _context.Waybills.Max(w => w.Id) + 1
                : 1;
            waybill.Id = newId;
            _context.Waybills.Add(waybill);
            return waybill;
        }

        public bool TransferProduct(int productId, int fromWarehouseId, int toWarehouseId, int quantity)
        {
            if (fromWarehouseId == toWarehouseId)
            {
                throw new ArgumentException("Нельзя переместить товар на тот же склад");
            }

            var product = _productService.GetById(productId);
            if (product == null)
            {
                throw new ArgumentException($"Товар с ID {productId} не найден");
            }

            if (product.StockQuantity < quantity)
            {
                throw new InvalidOperationException($"Недостаточно товара на складе. Доступно: {product.StockQuantity}");
            }

            var fromWarehouse = _context.Warehouses.FirstOrDefault(w => w.Id == fromWarehouseId);
            var toWarehouse = _context.Warehouses.FirstOrDefault(w => w.Id == toWarehouseId);

            if (fromWarehouse == null || toWarehouse == null)
            {
                throw new ArgumentException("Склад не найден");
            }

            product.StockQuantity -= quantity;

            var targetProduct = _context.Products.FirstOrDefault(p =>
                p.Article == product.Article && p.WarehouseId == toWarehouseId);

            if (targetProduct != null)
            {
                targetProduct.StockQuantity += quantity;
            }
            else
            {
                // копия товара на новом складе
                var newProduct = new Product
                {
                    Article = product.Article,
                    Name = product.Name,
                    Unit = product.Unit,
                    Price = product.Price,
                    CategoryId = product.CategoryId,
                    ManufacturerId = product.ManufacturerId,
                    SupplierId = product.SupplierId,
                    DiscountPercent = product.DiscountPercent,
                    StockQuantity = quantity,
                    WarehouseId = toWarehouseId,
                    Description = product.Description,
                    PhotoPath = product.PhotoPath
                };
                _productService.Add(newProduct);
            }

            // накладная
            var waybill = new Waybill(
                GenerateWaybillNumber(),
                WaybillType.Transfer,
                productId,
                quantity,
                fromWarehouseId,
                toWarehouseId
            );
            Add(waybill);

            return true;
        }

        public List<Waybill> GetWaybillsForProduct(int productId)
        {
            return _context.Waybills.Where(w => w.ProductId == productId).ToList();
        }

        public string GenerateWaybillNumber()
        {
            var date = DateTime.Now;
            var count = _context.Waybills.Count(w => w.Date.Date == date.Date) + 1;
            return $"N-{date:yyyyMMdd}-{count:D4}";
        }
    }
}