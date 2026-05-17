using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WarehouseLib.Models
{
    public class Manufacturer
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Manufacturer()
        {
            Name = "";
        }

        public Manufacturer(string name)
        {
            Name = name ?? "";
        }
    }
}