using System.ComponentModel.DataAnnotations;

namespace ProductStoreAPI.Models
{
    // Data received when a product is created through the API.
    // The photo is compulsory at creation time.
    public class CreateProductRequest
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(50)]
        public string Title { get; set; } = string.Empty;

        [StringLength(40)]
        public string? Brand { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(250)]
        public string Description { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "Price cannot be negative.")]
        public int Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative.")]
        public int Quantity { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Active";

        public IFormFile? Image { get; set; }
    }

    // Data received when a product is updated through the API.
    // The photo is optional here: it is replaced only when a new one is sent.
    public class UpdateProductRequest
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(50)]
        public string Title { get; set; } = string.Empty;

        [StringLength(40)]
        public string? Brand { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(250)]
        public string Description { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "Price cannot be negative.")]
        public int Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative.")]
        public int Quantity { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Active";

        public IFormFile? Image { get; set; }
    }
}
