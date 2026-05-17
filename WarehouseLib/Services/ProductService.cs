using System;
using System.Collections.Generic;
using System.Linq;
using WarehouseLib.Data;
using WarehouseLib.Models;

namespace WarehouseLib.Services
{
    public class ProductService : IProductService
    {
        private readonly DataContext _context;

        public ProductService()
        {
            _context = DataContext.Instance;
        }

        public List<Product> GetAll()
        {
            return _context.Products.ToList();
        }

        public List<Product> GetByWarehouseId(int warehouseId)
        {
            return _context.Products.Where(p => p.WarehouseId == warehouseId).ToList();
        }

        public Product GetById(int id)
        {
            return _context.Products.FirstOrDefault(p => p.Id == id);
        }

        public Product Add(Product product)
        {
            string errorMessage;
            if (!Validate(product, out errorMessage))
            {
                throw new ArgumentException(errorMessage);
            }

            int newId = _context.Products.Any()
                ? _context.Products.Max(p => p.Id) + 1
                : 1;
            product.Id = newId;

            product.Category = _context.Categories.First(c => c.Id == product.CategoryId);
            product.Manufacturer = _context.Manufacturers.First(m => m.Id == product.ManufacturerId);
            product.Supplier = _context.Suppliers.First(s => s.Id == product.SupplierId);
            product.SupplierName = product.Supplier.Name;
            product.Warehouse = _context.Warehouses.First(w => w.Id == product.WarehouseId);

            _context.Products.Add(product);
            product.Warehouse.Products.Add(product);

            return product;
        }

        public Product Update(Product product)
        {
            string errorMessage;
            if (!Validate(product, out errorMessage))
            {
                throw new ArgumentException(errorMessage);
            }

            var existing = GetById(product.Id);
            if (existing == null)
            {
                throw new KeyNotFoundException(string.Format("Товар с ID {0} не найден", product.Id));
            }

            if (existing.WarehouseId != product.WarehouseId)
            {
                if (existing.Warehouse != null)
                {
                    existing.Warehouse.Products.Remove(existing);
                }
                existing.Warehouse = _context.Warehouses.First(w => w.Id == product.WarehouseId);
                existing.Warehouse.Products.Add(existing);
            }

            existing.Article = product.Article;
            existing.Name = product.Name;
            existing.Unit = product.Unit;
            existing.Price = product.Price;
            existing.CategoryId = product.CategoryId;
            existing.ManufacturerId = product.ManufacturerId;
            existing.SupplierId = product.SupplierId;
            existing.DiscountPercent = product.DiscountPercent;
            existing.StockQuantity = product.StockQuantity;
            existing.Description = product.Description;
            existing.PhotoPath = product.PhotoPath;
            existing.WarehouseId = product.WarehouseId;

            var supplier = _context.Suppliers.FirstOrDefault(s => s.Id == product.SupplierId);
            existing.SupplierName = supplier != null ? supplier.Name : "";

            return existing;
        }

        public bool Delete(int id)
        {
            var product = GetById(id);
            if (product == null)
            {
                return false;
            }

            if (product.Warehouse != null)
            {
                product.Warehouse.Products.Remove(product);
            }
            return _context.Products.Remove(product);
        }

        public List<Product> Search(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return GetAll();
            }

            searchTerm = searchTerm.ToLower();
            return _context.Products.Where(p =>
                p.Name.ToLower().Contains(searchTerm) ||
                p.Article.ToLower().Contains(searchTerm) ||
                p.SupplierName.ToLower().Contains(searchTerm) ||
                (p.Description != null && p.Description.ToLower().Contains(searchTerm))
            ).ToList();
        }

        public bool Validate(Product product, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(product.Article))
            {
                errorMessage = "Артикул не может быть пустым";
                return false;
            }

            if (string.IsNullOrWhiteSpace(product.Name))
            {
                errorMessage = "Название товара не может быть пустым";
                return false;
            }

            if (string.IsNullOrWhiteSpace(product.Unit))
            {
                errorMessage = "Единица измерения не может быть пустой";
                return false;
            }

            if (product.Price < 0)
            {
                errorMessage = "Цена не может быть отрицательной";
                return false;
            }

            if (product.StockQuantity < 0)
            {
                errorMessage = "Количество не может быть отрицательным";
                return false;
            }

            if (product.CategoryId <= 0)
            {
                errorMessage = "Выберите категорию";
                return false;
            }

            if (product.ManufacturerId <= 0)
            {
                errorMessage = "Выберите производителя";
                return false;
            }

            if (product.SupplierId <= 0)
            {
                errorMessage = "Выберите поставщика";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        public Dictionary<string, string> GetLookupData()
        {
            var result = new Dictionary<string, string>();

            string categories = string.Join(",", _context.Categories.Select(c => string.Format("{0}|{1}", c.Id, c.Name)));
            result.Add("Categories", categories);

            string manufacturers = string.Join(",", _context.Manufacturers.Select(m => string.Format("{0}|{1}", m.Id, m.Name)));
            result.Add("Manufacturers", manufacturers);

            string suppliers = string.Join(",", _context.Suppliers.Select(s => string.Format("{0}|{1}", s.Id, s.Name)));
            result.Add("Suppliers", suppliers);

            return result;
        }
    }
}