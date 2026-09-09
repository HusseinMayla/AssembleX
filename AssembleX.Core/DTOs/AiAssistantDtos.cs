using AssembleX.Core.Enums;

namespace AssembleX.Core.DTOs
{
    public class AiBuildChatRequestDto
    {
        public int BuildId { get; set; }
        public string UserPrompt { get; set; } = string.Empty;
    }

    public class AiProposedChangeDto
    {
        public string SlotType { get; set; } = string.Empty; // e.g. "Gpu", "Cpu", "PowerSupply"
        public string CategorySlug { get; set; } = string.Empty; // e.g. "gpu", "cpu", "power-supply"
        public string Action { get; set; } = "replace"; // "replace", "add", "remove"
        public string? OldComponentName { get; set; }
        public int NewComponentId { get; set; }
        public string NewComponentName { get; set; } = string.Empty;
        public string? ManufacturerName { get; set; }
        public decimal NewPrice { get; set; }
        public decimal PriceDelta { get; set; }
        public int EstimatedWattage { get; set; }
        public string? Socket { get; set; }
        public string? ImageUrl { get; set; }
        public string? BackupSvgUrl { get; set; }
        public string? Reason { get; set; }
    }

    public class AiBuildChatResponseDto
    {
        public bool Success { get; set; } = true;
        public string Reply { get; set; } = string.Empty;
        public List<AiProposedChangeDto> Changes { get; set; } = new List<AiProposedChangeDto>();
        public string? ErrorMessage { get; set; }
    }
}
