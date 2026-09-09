using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace AssembleX.Core.DTOs
{
    public class ComponentSummaryDto
    {
        public int Id { get; set; }
        public string ModelName { get; set; } = string.Empty;
        public string? PartNumber { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string CategorySlug { get; set; } = string.Empty;
        public string ManufacturerName { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
        public decimal? BestRetailerPrice { get; set; }
        public int EstimatedWattage { get; set; }
        public string? Socket { get; set; }
        public string? FormFactor { get; set; }
        public string? ImageUrl { get; set; }
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public bool IsActive { get; set; }
        public string? SpecificationsJson { get; set; }

        public string BackupSvgUrl => GetCategoryBackupSvg(CategorySlug, ModelName);

        public static string GetCategoryBackupSvg(string categorySlug, string modelName)
        {
            var slug = (categorySlug ?? "").ToLowerInvariant();
            var name = (modelName ?? "").ToLowerInvariant();

            return slug switch
            {
                "gpu" => name.Contains("radeon") || name.Contains("rx 7") 
                    ? "/images/components/gpu-amd-triple.svg"
                    : name.Contains("arc") 
                        ? "/images/components/gpu-intel-arc.svg"
                        : (name.Contains("4070") && !name.Contains("ti")) || name.Contains("4060")
                            ? "/images/components/gpu-nvidia-dual.svg"
                            : "/images/components/gpu-nvidia-triple.svg",

                "cpu" => name.Contains("amd") || name.Contains("ryzen")
                    ? "/images/components/cpu-amd-am5.svg"
                    : "/images/components/cpu-intel-lga1700.svg",

                "ram" => name.Contains("ddr4")
                    ? "/images/components/ram-ddr4-black.svg"
                    : "/images/components/ram-ddr5-rgb.svg",

                "storage" => name.Contains("sata") || name.Contains("870")
                    ? "/images/components/storage-sata-ssd.svg"
                    : "/images/components/storage-nvme-m2.svg",

                "motherboard" => name.Contains("intel") || name.Contains("z790") || name.Contains("b760")
                    ? "/images/components/motherboard-intel.svg"
                    : "/images/components/motherboard-am5.svg",

                "power-supply" => "/images/components/psu-modular.svg",

                "case" => name.Contains("h6") || name.Contains("o11")
                    ? "/images/components/case-dual-chamber.svg"
                    : "/images/components/case-airflow.svg",

                "cpu-cooler" => name.Contains("kraken") || name.Contains("liquid") || name.Contains("icue") || name.Contains("aio") || name.Contains("freezer")
                    ? "/images/components/cooler-aio-360.svg"
                    : "/images/components/cooler-air-tower.svg",

                _ => "/images/components/default-component.svg"
            };
        }
    }

    public class ComponentDto : ComponentSummaryDto
    {
        public int CategoryId { get; set; }
        public int ManufacturerId { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }

    public class ComponentDetailsDto : ComponentDto
    {
        public List<RetailerListingDto> RetailerListings { get; set; } = new List<RetailerListingDto>();
        public List<ComponentReviewDto> Reviews { get; set; } = new List<ComponentReviewDto>();
        public Dictionary<string, string> ParsedSpecifications { get; set; } = new Dictionary<string, string>();
    }

    public class ComponentCreateDto
    {
        [Required(ErrorMessage = "Category is required")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Manufacturer is required")]
        public int ManufacturerId { get; set; }

        [Required(ErrorMessage = "Model Name is required")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Model name must be between 2 and 200 characters")]
        public string ModelName { get; set; } = string.Empty;

        public string? PartNumber { get; set; }

        [Range(0.01, 100000.00, ErrorMessage = "Base Price must be greater than 0")]
        public decimal BasePrice { get; set; }

        [Range(0, 5000, ErrorMessage = "Estimated Wattage must be a positive integer")]
        public int EstimatedWattage { get; set; }

        public string? Socket { get; set; }
        public string? FormFactor { get; set; }
        public string? SpecificationsJson { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class ComponentUpdateDto : ComponentCreateDto
    {
        public int Id { get; set; }
    }

    public class ComponentFilterDto
    {
        public string? Search { get; set; }
        public int? CategoryId { get; set; }
        public string? CategorySlug { get; set; }
        public int? ManufacturerId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? Socket { get; set; }
        public string? FormFactor { get; set; }
        public string? SortBy { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 12;
    }

    public class ComponentComparisonDto
    {
        public string CategorySlug { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public List<ComponentComparisonItemDto> Components { get; set; } = new List<ComponentComparisonItemDto>();
        public List<string> SpecKeys { get; set; } = new List<string>();
    }

    public class ComponentComparisonItemDto
    {
        public int Id { get; set; }
        public string ModelName { get; set; } = string.Empty;
        public string? PartNumber { get; set; }
        public string CategorySlug { get; set; } = string.Empty;
        public string ManufacturerName { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
        public decimal? BestRetailerPrice { get; set; }
        public int EstimatedWattage { get; set; }
        public string? Socket { get; set; }
        public string? FormFactor { get; set; }
        public string? ImageUrl { get; set; }
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public Dictionary<string, string> Specs { get; set; } = new Dictionary<string, string>();
        public List<RetailerListingDto> RetailerListings { get; set; } = new List<RetailerListingDto>();

        // Benchmark and comparison metrics
        public int BenchmarkScore { get; set; }
        public string BenchmarkLabel { get; set; } = string.Empty;
        public decimal PerformancePerDollar { get; set; }

        public string BackupSvgUrl => ComponentSummaryDto.GetCategoryBackupSvg(CategorySlug, ModelName);
    }
}
