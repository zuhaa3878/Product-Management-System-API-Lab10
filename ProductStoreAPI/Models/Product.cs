using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductStoreAPI.Models
{
    // Product entity of the Product Store API (SMT Lab 10 by Zoha Irfan).
    // Entity Framework Core maps this class to the dbo.products table,
    // the same table that Lab 08 and Lab 09 work with.
    [Table("products")]
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Title { get; set; } = string.Empty;

        [StringLength(40)]
        public string? Brand { get; set; }

        [Required]
        [StringLength(250)]
        public string Description { get; set; } = string.Empty;

        [StringLength(255)]
        public string ImagePath { get; set; } = string.Empty;

        public int Price { get; set; }

        public int Quantity { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Active";
    }
}
