using System;
using System.ComponentModel.DataAnnotations;

namespace PeripheralStoreApi.Models
{
    public class Peripheral
    {
        // Using the exact property name requested: ld
        [Key]
        public int ld { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(50)]
        public string Category { get; set; } // e.g., Keyboard, Mouse, Monitor

        [Range(0, int.MaxValue)]
        public int QuantityInStock { get; set; }

        [Range(0.0, double.MaxValue)]
        public decimal Price { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime AddedDate { get; set; } = DateTime.UtcNow;
    }
}
