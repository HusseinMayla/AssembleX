namespace AssembleX.Core.Entities
{
    public class Component
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public int ManufacturerId { get; set; }
        public string ModelName { get; set; } = string.Empty;
        public string? PartNumber { get; set; }
        public decimal BasePrice { get; set; }
        public int EstimatedWattage { get; set; }
        public string? Socket { get; set; }
        public string? FormFactor { get; set; }
        public string? SpecificationsJson { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Category Category { get; set; } = null!;
        public Manufacturer Manufacturer { get; set; } = null!;
        public ICollection<RetailerListing> RetailerListings { get; set; } = new List<RetailerListing>();
        public ICollection<BuildItem> BuildItems { get; set; } = new List<BuildItem>();
        public ICollection<ComponentReview> Reviews { get; set; } = new List<ComponentReview>();
    }
}
