using AssembleX.Core.DTOs;

namespace AssembleX.Web.Models
{
    public class HomeViewModel
    {
        public List<CategoryDto> Categories { get; set; } = new List<CategoryDto>();
        public List<ComponentSummaryDto> FeaturedComponents { get; set; } = new List<ComponentSummaryDto>();
        public List<PcBuildSummaryDto> TrendingBuilds { get; set; } = new List<PcBuildSummaryDto>();
        public int TotalComponents { get; set; }
        public int TotalBuilds { get; set; }
        public int TotalUsers { get; set; }
    }
}
