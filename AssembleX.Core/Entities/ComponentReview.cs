namespace AssembleX.Core.Entities
{
    public class ComponentReview
    {
        public int Id { get; set; }
        public int ComponentId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public int Rating { get; set; } // 1 to 5
        public string? Comment { get; set; }
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        // Navigation property
        public Component Component { get; set; } = null!;
    }
}
