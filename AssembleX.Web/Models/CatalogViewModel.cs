using AssembleX.Core.DTOs;
using AssembleX.Core.DTOs.Common;

namespace AssembleX.Web.Models
{
    public class CatalogViewModel
    {
        public PagedResult<ComponentSummaryDto> PagedComponents { get; set; } = new PagedResult<ComponentSummaryDto>();
        public List<CategoryDto> Categories { get; set; } = new List<CategoryDto>();
        public List<ManufacturerDto> Manufacturers { get; set; } = new List<ManufacturerDto>();
        public ComponentFilterDto Filter { get; set; } = new ComponentFilterDto();
    }

    public class ComponentComparisonPageViewModel
    {
        public ComponentComparisonDto Comparison { get; set; } = new ComponentComparisonDto();
        public List<CategoryDto> Categories { get; set; } = new List<CategoryDto>();
        public List<ComponentSummaryDto> AvailableCategoryComponents { get; set; } = new List<ComponentSummaryDto>();
        public string ActiveCategorySlug { get; set; } = "gpu";
    }
}
