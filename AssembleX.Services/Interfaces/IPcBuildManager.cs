using AssembleX.Core.DTOs;
using AssembleX.Core.DTOs.Common;

namespace AssembleX.Services.Interfaces
{
    public interface IPcBuildManager
    {
        Task<PagedResult<PcBuildSummaryDto>> GetPublicBuildsAsync(int pageNumber = 1, int pageSize = 9, string? search = null);
        Task<List<PcBuildSummaryDto>> GetUserBuildsAsync(string userId);
        Task<PcBuildDto?> GetBuildByIdAsync(int id);
        Task<PcBuildDto?> GetBuildByShareCodeAsync(string shareCode);
        Task<PcBuildDto> CreateBuildAsync(PcBuildCreateDto dto, string? userId, string? userDisplayName);
        Task UpdateBuildAsync(PcBuildUpdateDto dto, string? userId);
        Task DeleteBuildAsync(int id, string? userId, bool isAdmin = false);
        Task<PcBuildDto> DuplicateBuildAsync(int buildId, string? newUserId, string? newDisplayName);
        Task<BuildComparisonDto> CompareBuildsAsync(int build1Id, int build2Id);
        Task<int> CalculateTotalWattageAsync(IEnumerable<int> componentIds);
    }
}
