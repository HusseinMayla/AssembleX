using System.ComponentModel.DataAnnotations;

namespace AssembleX.Core.DTOs
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string IconClass { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int DisplayOrder { get; set; }
        public int ComponentCount { get; set; }
    }

    public class CategoryCreateDto
    {
        [Required(ErrorMessage = "Category name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Category name must be between 2 and 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category slug is required")]
        [RegularExpression(@"^[a-z0-9-]+$", ErrorMessage = "Slug must contain only lowercase letters, numbers, and hyphens")]
        public string Slug { get; set; } = string.Empty;

        public string IconClass { get; set; } = "bi-gear";
        public string? Description { get; set; }
        public int DisplayOrder { get; set; } = 0;
    }

    public class CategoryUpdateDto : CategoryCreateDto
    {
        public int Id { get; set; }
    }
}
