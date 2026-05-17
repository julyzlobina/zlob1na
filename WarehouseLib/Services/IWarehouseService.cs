using System.Collections.Generic;
using WarehouseLib.Models;

namespace WarehouseLib.Services
{
    public interface IWarehouseService
    {
        List<Warehouse> GetAll();
        List<Warehouse> GetByOrganizationId(int orgId);
        Warehouse GetById(int id);
        Warehouse Add(Warehouse warehouse);
        Warehouse Update(Warehouse warehouse);
        bool Delete(int id);
        bool Validate(Warehouse warehouse, out string errorMessage);
    }
}