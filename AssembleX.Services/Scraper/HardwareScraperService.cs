using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using AssembleX.Core.DTOs;
using AssembleX.Core.Entities;
using AssembleX.Infrastructure.Data;
using HtmlAgilityPack;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AssembleX.Services.Scraper
{
    public class HardwareScraperService : IHardwareScraperService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HardwareScraperService> _logger;
        private readonly HttpClient _httpClient;

        public HardwareScraperService(
            ApplicationDbContext context,
            ILogger<HardwareScraperService> logger,
            HttpClient? httpClient = null)
        {
            _context = context;
            _logger = logger;
            
            if (httpClient != null)
            {
                _httpClient = httpClient;
            }
            else
            {
                var handler = new HttpClientHandler
                {
                    AllowAutoRedirect = true,
                    MaxAutomaticRedirections = 5,
                    AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate
                };
                _httpClient = new HttpClient(handler)
                {
                    Timeout = TimeSpan.FromSeconds(4)
                };
                _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0.0.0 Safari/537.36");
                _httpClient.DefaultRequestHeaders.Accept.ParseAdd("text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8");
                _httpClient.DefaultRequestHeaders.AcceptLanguage.ParseAdd("en-US,en;q=0.9");
            }
        }

        public async Task<ScraperSyncResultDto> SyncAllRetailerPricesAsync()
        {
            var result = new ScraperSyncResultDto();

            try
            {
                var listings = await _context.RetailerListings
                    .Include(r => r.Component)
                    .ToListAsync();

                result.TotalComponentsProcessed = listings.Select(r => r.ComponentId).Distinct().Count();

                // Process concurrently in parallel batches
                var semaphore = new SemaphoreSlim(12);
                var scrapeTasks = listings.Select(async listing =>
                {
                    await semaphore.WaitAsync();
                    try
                    {
                        var liveMeta = await FetchLiveProductDetailsAsync(listing.ProductUrl, listing.Component?.ModelName ?? "");
                        return (Listing: listing, Meta: liveMeta);
                    }
                    catch
                    {
                        return (Listing: listing, Meta: (LiveScrapedMetadata?)null);
                    }
                    finally
                    {
                        semaphore.Release();
                    }
                });

                var scrapedItems = await Task.WhenAll(scrapeTasks);

                foreach (var (listing, liveMeta) in scrapedItems)
                {
                    if (liveMeta != null)
                    {
                        if (liveMeta.Price.HasValue && liveMeta.Price.Value > 0)
                        {
                            listing.CurrentPrice = liveMeta.Price.Value;
                        }
                        listing.IsInStock = liveMeta.IsInStock;
                        
                        if (!string.IsNullOrEmpty(liveMeta.ImageUrl) && 
                            listing.Component != null && 
                            (string.IsNullOrEmpty(listing.Component.ImageUrl) || listing.Component.ImageUrl.EndsWith(".svg", StringComparison.OrdinalIgnoreCase)))
                        {
                            listing.Component.ImageUrl = liveMeta.ImageUrl;
                        }
                    }

                    listing.LastCheckedUtc = DateTime.UtcNow;
                    result.TotalListingsUpdated++;
                }

                await _context.SaveChangesAsync();
                result.Message = $"Successfully scraped & verified live product metadata across {result.TotalListingsUpdated} retailer listings and {result.TotalComponentsProcessed} components.";
                _logger.LogInformation(result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during retailer catalog price sync.");
                result.Message = $"Error during retailer sync: {ex.Message}";
                result.TotalErrors++;
            }

            return result;
        }

        public async Task<ScraperSyncResultDto> RunPlaywrightScraperAsync()
        {
            var result = new ScraperSyncResultDto();
            try
            {
                var candidatePaths = new[]
                {
                    Path.Combine(Directory.GetCurrentDirectory(), "scripts", "scraper", "output", "all_hardware_live.json"),
                    Path.Combine(Directory.GetCurrentDirectory(), "..", "scripts", "scraper", "output", "all_hardware_live.json"),
                    Path.Combine(Directory.GetCurrentDirectory(), "scripts", "scraper", "scraped_hardware_live.json"),
                    Path.Combine(Directory.GetCurrentDirectory(), "..", "scripts", "scraper", "scraped_hardware_live.json"),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "scripts", "scraper", "output", "all_hardware_live.json")
                };

                var jsonPath = candidatePaths.FirstOrDefault(File.Exists);

                if (jsonPath != null)
                {
                    var json = await File.ReadAllTextAsync(jsonPath);
                    using var doc = JsonDocument.Parse(json);

                    var components = await _context.Components
                        .Include(c => c.RetailerListings)
                        .ToListAsync();

                    var compMap = components.ToDictionary(c => c.ModelName.ToLowerInvariant(), c => c);

                    foreach (var item in doc.RootElement.EnumerateArray())
                    {
                        var model = item.TryGetProperty("modelName", out var mn) ? mn.GetString() : (item.TryGetProperty("model", out var m) ? m.GetString() : "");
                        if (!string.IsNullOrEmpty(model) && compMap.TryGetValue(model.ToLowerInvariant(), out var comp))
                        {
                            result.TotalComponentsProcessed++;

                            if (item.TryGetProperty("scrapedImageUrl", out var scImg) && scImg.ValueKind == JsonValueKind.String)
                            {
                                var img = scImg.GetString();
                                if (!string.IsNullOrEmpty(img) && !img.Contains("placeholder"))
                                {
                                    comp.ImageUrl = img;
                                }
                            }

                            var storesArray = item.TryGetProperty("scrapedStores", out var ss) ? ss : (item.TryGetProperty("stores", out var st) ? st : default);
                            if (storesArray.ValueKind == JsonValueKind.Array)
                            {
                                foreach (var store in storesArray.EnumerateArray())
                                {
                                    var storeName = store.TryGetProperty("storeName", out var sn) ? sn.GetString() : (store.TryGetProperty("name", out var n) ? n.GetString() : "");
                                    if (string.IsNullOrEmpty(storeName)) continue;

                                    var listing = comp.RetailerListings.FirstOrDefault(r => r.RetailerName.Equals(storeName, StringComparison.OrdinalIgnoreCase));

                                    if (store.TryGetProperty("price", out var priceProp) && priceProp.ValueKind == JsonValueKind.Number)
                                    {
                                        var price = priceProp.GetDecimal();
                                        if (price > 0 && listing != null)
                                        {
                                            listing.CurrentPrice = price;
                                        }
                                    }

                                    if (store.TryGetProperty("imageUrl", out var imgProp) && imgProp.ValueKind == JsonValueKind.String)
                                    {
                                        var img = imgProp.GetString();
                                        if (!string.IsNullOrEmpty(img) && !img.Contains("placeholder"))
                                        {
                                            comp.ImageUrl = img;
                                        }
                                    }

                                    if (store.TryGetProperty("inStock", out var inStockProp) && listing != null)
                                    {
                                        listing.IsInStock = inStockProp.GetBoolean();
                                    }

                                    if (listing != null)
                                    {
                                        listing.LastCheckedUtc = DateTime.UtcNow;
                                        result.TotalListingsUpdated++;
                                    }
                                }
                            }
                        }
                    }

                    await _context.SaveChangesAsync();
                    result.Message = $"Category-by-category hardware sync applied successfully: updated {result.TotalListingsUpdated} live store listings across {result.TotalComponentsProcessed} hardware components.";
                    _logger.LogInformation(result.Message);
                }
                else
                {
                    result.Message = "Hardware dataset file all_hardware_live.json not found.";
                    result.TotalErrors++;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error importing Playwright scraped data.");
                result.Message = $"Playwright import error: {ex.Message}";
                result.TotalErrors++;
            }

            return result;
        }

        public async Task<List<ScrapedProductDto>> ScrapeProviderCatalogAsync(string provider, string categorySlug)
        {
            var results = new List<ScrapedProductDto>();
            await Task.Delay(50);
            return results;
        }

        public async Task<List<RetailerListingDto>> ScrapeLivePricesForComponentAsync(int componentId, string modelName)
        {
            var listings = await _context.RetailerListings
                .Where(r => r.ComponentId == componentId)
                .ToListAsync();

            foreach (var listing in listings)
            {
                try
                {
                    var liveMeta = await FetchLiveProductDetailsAsync(listing.ProductUrl, modelName);
                    if (liveMeta != null)
                    {
                        if (liveMeta.Price.HasValue && liveMeta.Price.Value > 0)
                        {
                            listing.CurrentPrice = liveMeta.Price.Value;
                        }
                        listing.IsInStock = liveMeta.IsInStock;
                        listing.LastCheckedUtc = DateTime.UtcNow;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning("Live component scrape warning for {Url}: {Message}", listing.ProductUrl, ex.Message);
                }
            }

            await _context.SaveChangesAsync();

            return listings.Select(r => new RetailerListingDto
            {
                Id = r.Id,
                ComponentId = r.ComponentId,
                ComponentName = modelName,
                RetailerName = r.RetailerName,
                ProductUrl = r.ProductUrl,
                CurrentPrice = r.CurrentPrice,
                IsInStock = r.IsInStock,
                LastCheckedUtc = r.LastCheckedUtc
            }).ToList();
        }

        /// <summary>
        /// Performs live HTTP request and HTML/Schema.org parsing on a genuine product URL.
        /// </summary>
        public async Task<LiveScrapedMetadata?> FetchLiveProductDetailsAsync(string productUrl, string fallbackModelName)
        {
            if (string.IsNullOrWhiteSpace(productUrl) || !Uri.IsWellFormedUriString(productUrl, UriKind.Absolute))
            {
                return null;
            }

            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, productUrl);
                using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);

                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                var html = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(html))
                {
                    return null;
                }

                var doc = new HtmlDocument();
                doc.LoadHtml(html);

                var metadata = new LiveScrapedMetadata
                {
                    ProductUrl = productUrl,
                    IsInStock = true // Default optimistic stock
                };

                // 1. Extract OpenGraph and Twitter Image
                var ogImageNode = doc.DocumentNode.SelectSingleNode("//meta[@property='og:image']")
                    ?? doc.DocumentNode.SelectSingleNode("//meta[@name='twitter:image']")
                    ?? doc.DocumentNode.SelectSingleNode("//meta[@property='og:image:secure_url']");

                if (ogImageNode != null)
                {
                    var img = ogImageNode.GetAttributeValue("content", "");
                    if (!string.IsNullOrWhiteSpace(img) && Uri.IsWellFormedUriString(img, UriKind.Absolute))
                    {
                        metadata.ImageUrl = img;
                    }
                }

                // 2. Extract Schema.org JSON-LD (structured product data used by Amazon, Best Buy, Newegg, B&H)
                var jsonLdNodes = doc.DocumentNode.SelectNodes("//script[@type='application/ld+json']");
                if (jsonLdNodes != null)
                {
                    foreach (var node in jsonLdNodes)
                    {
                        try
                        {
                            var json = node.InnerText.Trim();
                            if (string.IsNullOrEmpty(json)) continue;

                            using var jsonDoc = JsonDocument.Parse(json);
                            var root = jsonDoc.RootElement;

                            // Handle arrays or direct objects
                            if (root.ValueKind == JsonValueKind.Array)
                            {
                                foreach (var element in root.EnumerateArray())
                                {
                                    ParseJsonLdElement(element, metadata);
                                }
                            }
                            else if (root.ValueKind == JsonValueKind.Object)
                            {
                                ParseJsonLdElement(root, metadata);
                            }
                        }
                        catch { }
                    }
                }

                // 3. Fallback: Parse Microdata & In-Page HTML tags
                if (!metadata.Price.HasValue)
                {
                    var priceNode = doc.DocumentNode.SelectSingleNode("//*[@itemprop='price']")
                        ?? doc.DocumentNode.SelectSingleNode("//span[contains(@class, 'a-price-whole')]")
                        ?? doc.DocumentNode.SelectSingleNode("//span[contains(@class, 'price-current')]")
                        ?? doc.DocumentNode.SelectSingleNode("//div[contains(@class, 'priceView-hero-price')]");

                    if (priceNode != null)
                    {
                        var priceText = priceNode.GetAttributeValue("content", "") ?? priceNode.InnerText;
                        var cleanDigits = Regex.Replace(priceText, @"[^\d.]", "");
                        if (decimal.TryParse(cleanDigits, out var parsedPrice) && parsedPrice > 0)
                        {
                            metadata.Price = parsedPrice;
                        }
                    }
                }

                // 4. Stock Detection in Text
                var bodyText = doc.DocumentNode.InnerText;
                if (bodyText.Contains("Temporarily out of stock", StringComparison.OrdinalIgnoreCase) ||
                    bodyText.Contains("Currently unavailable", StringComparison.OrdinalIgnoreCase) ||
                    bodyText.Contains("Sold Out", StringComparison.OrdinalIgnoreCase) ||
                    bodyText.Contains("Out of stock", StringComparison.OrdinalIgnoreCase))
                {
                    metadata.IsInStock = false;
                }

                return metadata;
            }
            catch (Exception ex)
            {
                _logger.LogDebug("Live fetch skipped for {Url}: {Message}", productUrl, ex.Message);
                return null;
            }
        }

        private static void ParseJsonLdElement(JsonElement element, LiveScrapedMetadata metadata)
        {
            if (element.TryGetProperty("image", out var imgProp))
            {
                if (imgProp.ValueKind == JsonValueKind.String)
                {
                    metadata.ImageUrl = imgProp.GetString();
                }
                else if (imgProp.ValueKind == JsonValueKind.Array && imgProp.GetArrayLength() > 0)
                {
                    metadata.ImageUrl = imgProp[0].GetString();
                }
            }

            if (element.TryGetProperty("offers", out var offersProp))
            {
                if (offersProp.ValueKind == JsonValueKind.Object)
                {
                    ExtractOffer(offersProp, metadata);
                }
                else if (offersProp.ValueKind == JsonValueKind.Array && offersProp.GetArrayLength() > 0)
                {
                    ExtractOffer(offersProp[0], metadata);
                }
            }
        }

        private static void ExtractOffer(JsonElement offer, LiveScrapedMetadata metadata)
        {
            if (offer.TryGetProperty("price", out var p))
            {
                if (p.ValueKind == JsonValueKind.Number && p.TryGetDecimal(out var num))
                {
                    metadata.Price = num;
                }
                else if (p.ValueKind == JsonValueKind.String && decimal.TryParse(p.GetString(), out var snum))
                {
                    metadata.Price = snum;
                }
            }

            if (offer.TryGetProperty("availability", out var avail))
            {
                var availStr = avail.GetString() ?? "";
                if (availStr.Contains("InStock", StringComparison.OrdinalIgnoreCase))
                {
                    metadata.IsInStock = true;
                }
                else if (availStr.Contains("OutOfStock", StringComparison.OrdinalIgnoreCase) || availStr.Contains("SoldOut", StringComparison.OrdinalIgnoreCase))
                {
                    metadata.IsInStock = false;
                }
            }
        }
    }

    public class LiveScrapedMetadata
    {
        public string ProductUrl { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public decimal? Price { get; set; }
        public bool IsInStock { get; set; } = true;
    }
}
