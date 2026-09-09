using AssembleX.Core.DTOs;

namespace AssembleX.Services.Interfaces
{
    public interface IReviewManager
    {
        Task<ComponentReviewDto> AddReviewAsync(ComponentReviewCreateDto dto, string userId, string userName);
        Task<List<ComponentReviewDto>> GetComponentReviewsAsync(int componentId);
        Task<List<ComponentReviewDto>> GetUserReviewsAsync(string userId);
        Task DeleteReviewAsync(int reviewId, string userId, bool isAdmin = false);
    }

    public interface IRetailerListingManager
    {
        Task<List<RetailerListingDto>> GetListingsByComponentIdAsync(int componentId);
        Task<RetailerListingDto> CreateListingAsync(RetailerListingCreateDto dto);
        Task UpdateListingAsync(RetailerListingUpdateDto dto);
        Task DeleteListingAsync(int id);
    }

    public interface IReportManager
    {
        Task<DashboardMetricsDto> GetDashboardMetricsAsync();
        Task<byte[]> ExportComponentsCsvAsync();
        Task<byte[]> ExportBuildsCsvAsync();
    }
}
