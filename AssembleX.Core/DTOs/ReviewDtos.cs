using System.ComponentModel.DataAnnotations;

namespace AssembleX.Core.DTOs
{
    public class ComponentReviewDto
    {
        public int Id { get; set; }
        public int ComponentId { get; set; }
        public string ComponentName { get; set; } = string.Empty;
        public string? ComponentImageUrl { get; set; }
        public string? CategoryName { get; set; }
        public string? CategorySlug { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }

    public class ComponentReviewCreateDto
    {
        [Required]
        public int ComponentId { get; set; }

        [Required(ErrorMessage = "Rating is required")]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5 stars")]
        public int Rating { get; set; }

        [StringLength(1000, ErrorMessage = "Review comment cannot exceed 1000 characters")]
        public string? Comment { get; set; }
    }
}
