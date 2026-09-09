namespace AssembleX.Core.DTOs
{
    public class DashboardMetricsDto
    {
        public int TotalComponents { get; set; }
        public int TotalCategories { get; set; }
        public int TotalManufacturers { get; set; }
        public int TotalBuilds { get; set; }
        public int PublicBuildsCount { get; set; }
        public int TotalUsers { get; set; }
        public decimal AverageBuildPrice { get; set; }
        public int AverageBuildWattage { get; set; }

        public List<PopularComponentMetricDto> TopComponentsInBuilds { get; set; } = new List<PopularComponentMetricDto>();
        public List<CategoryDistributionDto> CategoryDistribution { get; set; } = new List<CategoryDistributionDto>();
        public List<RecentBuildMetricDto> RecentBuilds { get; set; } = new List<RecentBuildMetricDto>();
    }

    public class PopularComponentMetricDto
    {
        public int ComponentId { get; set; }
        public string ModelName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
        public int TimesUsedInBuilds { get; set; }
    }

    public class CategoryDistributionDto
    {
        public string CategoryName { get; set; } = string.Empty;
        public int ComponentCount { get; set; }
        public decimal AverageCategoryPrice { get; set; }
    }

    public class RecentBuildMetricDto
    {
        public int Id { get; set; }
        public string BuildName { get; set; } = string.Empty;
        public string? UserDisplayName { get; set; }
        public decimal TotalPrice { get; set; }
        public int TotalWattage { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }

    public class ReportFilterDto
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? CategoryId { get; set; }
        public string Format { get; set; } = "csv"; // "csv", "json"
    }
}
