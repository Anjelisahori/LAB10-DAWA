using System.ComponentModel.DataAnnotations;

namespace LAB10.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public string Name { get; set; }
        public string Price { get; set; }
        public string Description { get; set; }
        public int IsActive { get; set; } = 1;

        // Relación
        public int CategoryID { get; set; }
        public Category? Category { get; set; }
    }
}
