using System.Collections.Generic;
using WarehouseLib.Models;

namespace WarehouseLib.Services
{
    public interface IProductService
    {
        List<Product> GetAll();
        List<Product> GetByWarehouseId(int warehouseId);
        Product GetById(int id);
        Product Add(Product product);
        Product Update(Product product);
        bool Delete(int id);
        List<Product> Search(string searchTerm);
        bool Validate(Product product, out string errorMessage);
        Dictionary<string, string> GetLookupData();
    }
}