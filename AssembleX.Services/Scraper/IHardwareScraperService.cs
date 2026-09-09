using AssembleX.Core.DTOs;

namespace AssembleX.Services.Scraper
{
    public interface IHardwareScraperService
    {
        Task<ScraperSyncResultDto> SyncAllRetailerPricesAsync();
        Task<ScraperSyncResultDto> RunPlaywrightScraperAsync();
        Task<List<ScrapedProductDto>> ScrapeProviderCatalogAsync(string provider, string categorySlug);
        Task<List<RetailerListingDto>> ScrapeLivePricesForComponentAsync(int componentId, string modelName);
    }
}
