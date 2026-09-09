using AssembleX.Core.DTOs;
using AssembleX.Core.Enums;

namespace AssembleX.Web.Models
{
    public class BuilderSlotModel
    {
        public ComponentSlotType SlotType { get; set; }
        public string Title { get; set; } = string.Empty;
        public string CategorySlug { get; set; } = string.Empty;
        public string IconClass { get; set; } = "bi-gear";
        public bool IsRequired { get; set; }
        public ComponentSummaryDto? SelectedComponent { get; set; }
        public int Quantity { get; set; } = 1;
    }

    public class BuilderViewModel
    {
        public int? BuildId { get; set; }
        public string BuildName { get; set; } = "My Custom Gaming Rig";
        public string? Description { get; set; }
        public string? ShareCode { get; set; }
        public bool IsPublic { get; set; } = true;
        public List<BuilderSlotModel> Slots { get; set; } = new List<BuilderSlotModel>();
        public decimal TotalPrice => Slots.Where(s => s.SelectedComponent != null).Sum(s => s.SelectedComponent!.BasePrice * s.Quantity);
        public int TotalWattage => Slots.Where(s => s.SelectedComponent != null).Sum(s => s.SelectedComponent!.EstimatedWattage * s.Quantity);
    }
}
