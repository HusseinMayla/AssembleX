namespace AssembleX.Core.Entities
{
    public class RetailerListing
    {
        public int Id { get; set; }
        public int ComponentId { get; set; }
        public string RetailerName { get; set; } = string.Empty;
        public string ProductUrl { get; set; } = string.Empty;
        public decimal CurrentPrice { get; set; }
        public bool IsInStock { get; set; } = true;
        public DateTime LastCheckedUtc { get; set; } = DateTime.UtcNow;

        // Navigation property
        public Component Component { get; set; } = null!;
    }
}
