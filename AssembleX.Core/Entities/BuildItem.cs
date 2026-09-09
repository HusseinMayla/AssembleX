using AssembleX.Core.Enums;

namespace AssembleX.Core.Entities
{
    public class BuildItem
    {
        public int Id { get; set; }
        public int PcBuildId { get; set; }
        public int ComponentId { get; set; }
        public ComponentSlotType SlotType { get; set; }
        public int Quantity { get; set; } = 1;
        public decimal UnitPriceAtAddition { get; set; }

        // Navigation properties
        public PcBuild PcBuild { get; set; } = null!;
        public Component Component { get; set; } = null!;
    }
}
