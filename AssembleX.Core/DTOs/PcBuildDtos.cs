using System.ComponentModel.DataAnnotations;
using AssembleX.Core.Enums;

namespace AssembleX.Core.DTOs
{
    public class BuildItemDto
    {
        public int Id { get; set; }
        public int PcBuildId { get; set; }
        public int ComponentId { get; set; }
        public ComponentSlotType SlotType { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPriceAtAddition { get; set; }
        public decimal TotalPrice => UnitPriceAtAddition * Quantity;

        // Component Summary
        public string ComponentModelName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string CategorySlug { get; set; } = string.Empty;
        public string CategoryIconClass { get; set; } = string.Empty;
        public string ManufacturerName { get; set; } = string.Empty;
        public int EstimatedWattage { get; set; }
        public string? ImageUrl { get; set; }
        public string? Socket { get; set; }
        public string? FormFactor { get; set; }

        public string BackupSvgUrl => ComponentSummaryDto.GetCategoryBackupSvg(CategorySlug, ComponentModelName);
    }

    public class BuildItemAddDto
    {
        [Required]
        public int ComponentId { get; set; }

        [Required]
        public ComponentSlotType SlotType { get; set; }

        [Range(1, 16, ErrorMessage = "Quantity must be between 1 and 16")]
        public int Quantity { get; set; } = 1;
    }

    public class PcBuildSummaryDto
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public string? UserDisplayName { get; set; }
        public string BuildName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string ShareCode { get; set; } = string.Empty;
        public bool IsPublic { get; set; }
        public decimal TotalPrice { get; set; }
        public int TotalWattage { get; set; }
        public PerformanceTier EstimatedPerformanceTier { get; set; }
        public int ItemCount { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public DateTime UpdatedAtUtc { get; set; }
    }

    public class PcBuildDto : PcBuildSummaryDto
    {
        public List<BuildItemDto> Items { get; set; } = new List<BuildItemDto>();
    }

    public class PcBuildCreateDto
    {
        [Required(ErrorMessage = "Build name is required")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "Build name must be between 3 and 150 characters")]
        public string BuildName { get; set; } = string.Empty;

        public string? Description { get; set; }
        public bool IsPublic { get; set; } = true;
        public List<BuildItemAddDto> Items { get; set; } = new List<BuildItemAddDto>();
    }

    public class PcBuildUpdateDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Build name is required")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "Build name must be between 3 and 150 characters")]
        public string BuildName { get; set; } = string.Empty;

        public string? Description { get; set; }
        public bool IsPublic { get; set; }
        public List<BuildItemAddDto> Items { get; set; } = new List<BuildItemAddDto>();
    }

    public class BuildComparisonDto
    {
        public PcBuildDto Build1 { get; set; } = null!;
        public PcBuildDto Build2 { get; set; } = null!;
        public decimal PriceDifference => Build1.TotalPrice - Build2.TotalPrice;
        public int WattageDifference => Build1.TotalWattage - Build2.TotalWattage;
    }
}
