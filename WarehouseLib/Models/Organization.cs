using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using System.Collections.ObjectModel;

namespace WarehouseLib.Models
{
    public class Organization
    {
        public int Id { get; set; }
        public string OrgName { get; set; }
        public ObservableCollection<Warehouse> Warehouses { get; set; }

        public Organization()
        {
            OrgName = "";
            Warehouses = new ObservableCollection<Warehouse>();
        }

        public Organization(string name) : this()
        {
            OrgName = name ?? "";
        }
    }
}