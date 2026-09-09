using System.ComponentModel.DataAnnotations;

namespace AssembleX.Core.DTOs
{
    public class RetailerListingDto
    {
        public int Id { get; set; }
        public int ComponentId { get; set; }
        public string ComponentName { get; set; } = string.Empty;
        public string RetailerName { get; set; } = string.Empty;
        public string ProductUrl { get; set; } = string.Empty;
        public decimal CurrentPrice { get; set; }
        public bool IsInStock { get; set; }
        public DateTime LastCheckedUtc { get; set; }
    }

    public class RetailerListingCreateDto
    {
        [Required]
        public int ComponentId { get; set; }

        [Required(ErrorMessage = "Retailer name is required")]
        [StringLength(100, ErrorMessage = "Retailer name cannot exceed 100 characters")]
        public string RetailerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Product URL is required")]
        [Url(ErrorMessage = "Please enter a valid URL")]
        public string ProductUrl { get; set; } = string.Empty;

        [Range(0.01, 100000.00, ErrorMessage = "Price must be greater than 0")]
        public decimal CurrentPrice { get; set; }

        public bool IsInStock { get; set; } = true;
    }

    public class RetailerListingUpdateDto : RetailerListingCreateDto
    {
        public int Id { get; set; }
    }
}
