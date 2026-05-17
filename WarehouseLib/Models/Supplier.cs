using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WarehouseLib.Models
{
    public class Supplier
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Supplier()
        {
            Name = "";
        }

        public Supplier(string name)
        {
            Name = name ?? "";
        }
    }
}