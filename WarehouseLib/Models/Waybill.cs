using System;

namespace WarehouseLib.Models
{
    public enum WaybillType
    {
        Transfer,
        Income,
        Outcome
    }

    public class Waybill
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public DateTime Date { get; set; }
        public WaybillType Type { get; set; }
        public int? FromWarehouseId { get; set; }
        public int? ToWarehouseId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public string Description { get; set; }

        public Waybill()
        {
            Number = "";
            Description = "";
        }

        public Waybill(string number, WaybillType type, int productId, int quantity, int? fromWarehouseId = null, int? toWarehouseId = null) : this()
        {
            Number = number ?? "";
            Date = DateTime.Now;
            Type = type;
            ProductId = productId;
            Quantity = quantity;
            FromWarehouseId = fromWarehouseId;
            ToWarehouseId = toWarehouseId;
        }
    }
}