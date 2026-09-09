using System.ComponentModel.DataAnnotations;

namespace AssembleX.Core.DTOs
{
    public class ManufacturerDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? WebsiteUrl { get; set; }
        public string? LogoUrl { get; set; }
        public string? Country { get; set; }
        public int ComponentCount { get; set; }
    }

    public class ManufacturerCreateDto
    {
        [Required(ErrorMessage = "Manufacturer name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Manufacturer name must be between 2 and 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Manufacturer slug is required")]
        [RegularExpression(@"^[a-z0-9-]+$", ErrorMessage = "Slug must contain only lowercase letters, numbers, and hyphens")]
        public string Slug { get; set; } = string.Empty;

        [Url(ErrorMessage = "Please enter a valid website URL")]
        public string? WebsiteUrl { get; set; }

        public string? LogoUrl { get; set; }
        public string? Country { get; set; }
    }

    public class ManufacturerUpdateDto : ManufacturerCreateDto
    {
        public int Id { get; set; }
    }
}
