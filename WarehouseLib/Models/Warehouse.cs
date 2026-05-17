using System.Collections.Generic;

namespace WarehouseLib.Models
{
    public class Warehouse
    {
        public int Id { get; set; }
        public string WhName { get; set; }
        public string WhAddress { get; set; }
        public int OrgId { get; set; }
        public Organization Organization { get; set; }
        public List<Product> Products { get; set; }

        public Warehouse()
        {
            WhName = "";
            WhAddress = "";
            Organization = null;
            Products = new List<Product>();
        }

        public Warehouse(string name, string address, int orgid) : this()
        {
            WhName = name ?? "";
            WhAddress = address ?? "";
            OrgId = orgid;
        }
    }
}