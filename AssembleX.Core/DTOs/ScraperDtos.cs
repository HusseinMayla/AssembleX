namespace AssembleX.Core.DTOs
{
    public class ScrapedProductDto
    {
        public string ModelName { get; set; } = string.Empty;
        public string CategorySlug { get; set; } = string.Empty;
        public string ManufacturerName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string RetailerName { get; set; } = string.Empty;
        public string ProductUrl { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public int EstimatedWattage { get; set; }
        public string? Socket { get; set; }
        public string? FormFactor { get; set; }
        public Dictionary<string, string> Specifications { get; set; } = new Dictionary<string, string>();
        public bool IsInStock { get; set; } = true;
    }

    public class ScraperSyncResultDto
    {
        public int TotalComponentsProcessed { get; set; }
        public int TotalListingsUpdated { get; set; }
        public int TotalErrors { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
    }
}
