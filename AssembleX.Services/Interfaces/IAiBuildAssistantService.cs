using AssembleX.Core.DTOs;

namespace AssembleX.Services.Interfaces
{
    public interface IAiBuildAssistantService
    {
        Task<AiBuildChatResponseDto> ProcessBuildQueryAsync(int buildId, string userPrompt);
    }
}
