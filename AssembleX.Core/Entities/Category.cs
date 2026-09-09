namespace AssembleX.Core.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string IconClass { get; set; } = "bi-gear";
        public string? Description { get; set; }
        public int DisplayOrder { get; set; }

        public ICollection<Component> Components { get; set; } = new List<Component>();
    }
}
