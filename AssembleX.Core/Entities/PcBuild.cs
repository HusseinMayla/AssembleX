using AssembleX.Core.Enums;

namespace AssembleX.Core.Entities
{
    public class PcBuild
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public string? UserDisplayName { get; set; }
        public string BuildName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string ShareCode { get; set; } = string.Empty;
        public bool IsPublic { get; set; } = false;
        public decimal TotalPrice { get; set; }
        public int TotalWattage { get; set; }
        public PerformanceTier EstimatedPerformanceTier { get; set; } = PerformanceTier.MidRange;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

        // Navigation property
        public ICollection<BuildItem> BuildItems { get; set; } = new List<BuildItem>();
    }
}
