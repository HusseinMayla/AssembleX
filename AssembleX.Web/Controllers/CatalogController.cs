using System.Security.Claims;
using AssembleX.Core.DTOs;
using AssembleX.Services.Interfaces;
using AssembleX.Services.Scraper;
using AssembleX.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssembleX.Web.Controllers
{
    [AllowAnonymous]
    public class CatalogController : Controller
    {
        private readonly IComponentManager _componentManager;
        private readonly ICategoryManager _categoryManager;
        private readonly IManufacturerManager _manufacturerManager;
        private readonly IReviewManager _reviewManager;
        private readonly IHardwareScraperService _scraperService;

        public CatalogController(
            IComponentManager componentManager,
            ICategoryManager categoryManager,
            IManufacturerManager manufacturerManager,
            IReviewManager reviewManager,
            IHardwareScraperService scraperService)
        {
            _componentManager = componentManager;
            _categoryManager = categoryManager;
            _manufacturerManager = manufacturerManager;
            _reviewManager = reviewManager;
            _scraperService = scraperService;
        }

        public async Task<IActionResult> Index([FromQuery] ComponentFilterDto filter)
        {
            var pagedComponents = await _componentManager.GetFilteredComponentsAsync(filter);
            var categories = await _categoryManager.GetAllCategoriesAsync();
            var manufacturers = await _manufacturerManager.GetAllManufacturersAsync();

            var viewModel = new CatalogViewModel
            {
                PagedComponents = pagedComponents,
                Categories = categories,
                Manufacturers = manufacturers,
                Filter = filter
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Details(int id)
        {
            var component = await _componentManager.GetComponentDetailsByIdAsync(id);
            if (component == null)
            {
                return NotFound();
            }

            // Get similar components from same category
            var similar = await _componentManager.GetComponentsByCategorySlugAsync(component.CategorySlug);
            ViewBag.SimilarComponents = similar.Where(c => c.Id != id).Take(4).ToList();

            return View(component);
        }

        public async Task<IActionResult> Compare([FromQuery] string? category, [FromQuery] string? ids)
        {
            var categories = await _categoryManager.GetAllCategoriesAsync();
            var targetSlug = string.IsNullOrWhiteSpace(category) ? "gpu" : category.ToLowerInvariant();

            var selectedIds = new List<int>();
            if (!string.IsNullOrWhiteSpace(ids))
            {
                selectedIds = ids.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                 .Select(s => int.TryParse(s.Trim(), out var n) ? n : 0)
                                 .Where(n => n > 0)
                                 .Distinct()
                                 .Take(4)
                                 .ToList();
            }

            var comparison = await _componentManager.CompareComponentsAsync(targetSlug, selectedIds);
            var availableCategoryComponents = await _componentManager.GetComponentsByCategorySlugAsync(targetSlug);

            var viewModel = new ComponentComparisonPageViewModel
            {
                Comparison = comparison,
                Categories = categories,
                AvailableCategoryComponents = availableCategoryComponents,
                ActiveCategorySlug = targetSlug
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> ApiGetCategoryParts(string categorySlug)
        {
            var parts = await _componentManager.GetComponentsByCategorySlugAsync(categorySlug);
            return Json(parts);
        }

        [HttpPost("api/catalog/sync-prices")]
        [HttpGet("api/catalog/sync-prices")]
        public async Task<IActionResult> ApiSyncPrices()
        {
            var result = await _scraperService.SyncAllRetailerPricesAsync();
            return Ok(result);
        }

        [HttpPost("api/catalog/sync-playwright")]
        [HttpGet("api/catalog/sync-playwright")]
        public async Task<IActionResult> ApiSyncPlaywright()
        {
            var result = await _scraperService.RunPlaywrightScraperAsync();
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Staff")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SyncScrapedPrices(string? returnUrl)
        {
            var result = await _scraperService.SyncAllRetailerPricesAsync();
            TempData["SuccessMessage"] = result.Message;

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(ComponentReviewCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please provide a valid rating (1-5 stars).";
                return RedirectToAction(nameof(Details), new { id = dto.ComponentId });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous";
            var userName = User.Identity?.Name ?? "Verified Buyer";

            await _reviewManager.AddReviewAsync(dto, userId, userName);
            TempData["SuccessMessage"] = "Thank you! Your review has been published.";

            return RedirectToAction(nameof(Details), new { id = dto.ComponentId });
        }
    }
}
