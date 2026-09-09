namespace AssembleX.Core.Entities
{
    public class Manufacturer
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? WebsiteUrl { get; set; }
        public string? LogoUrl { get; set; }
        public string? Country { get; set; }

        public ICollection<Component> Components { get; set; } = new List<Component>();
    }
}
