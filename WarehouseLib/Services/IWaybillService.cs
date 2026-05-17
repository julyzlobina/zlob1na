using System.Collections.Generic;
using WarehouseLib.Models;

namespace WarehouseLib.Services
{
    public interface IWaybillService
    {
        List<Waybill> GetAll();
        List<Waybill> GetByWarehouseId(int warehouseId);
        Waybill Add(Waybill waybill);
        bool TransferProduct(int productId, int fromWarehouseId, int toWarehouseId, int quantity);
        List<Waybill> GetWaybillsForProduct(int productId);
        string GenerateWaybillNumber();
    }
}