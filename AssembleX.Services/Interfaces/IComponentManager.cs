using AssembleX.Core.DTOs;
using AssembleX.Core.DTOs.Common;

namespace AssembleX.Services.Interfaces
{
    public interface IComponentManager
    {
        Task<PagedResult<ComponentSummaryDto>> GetFilteredComponentsAsync(ComponentFilterDto filter);
        Task<ComponentDetailsDto?> GetComponentDetailsByIdAsync(int id);
        Task<ComponentDto?> GetComponentByIdAsync(int id);
        Task<List<ComponentSummaryDto>> GetFeaturedComponentsAsync(int count = 6);
        Task<List<ComponentSummaryDto>> GetComponentsByCategorySlugAsync(string categorySlug);
        Task<List<ComponentSummaryDto>> GetComponentsByIdsAsync(IEnumerable<int> ids);
        Task<ComponentComparisonDto> CompareComponentsAsync(string categorySlug, List<int> componentIds);
        Task<ComponentDto> CreateComponentAsync(ComponentCreateDto dto);
        Task UpdateComponentAsync(ComponentUpdateDto dto);
        Task DeleteComponentAsync(int id);
    }
}
