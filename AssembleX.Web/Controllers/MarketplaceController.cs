using System.Security.Claims;
using AssembleX.Core.DTOs;
using AssembleX.Core.Enums;
using AssembleX.Services.Interfaces;
using AssembleX.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssembleX.Web.Controllers
{
    public class MarketplaceController : Controller
    {
        private readonly IComponentManager _componentManager;
        private readonly ICategoryManager _categoryManager;
        private readonly IManufacturerManager _manufacturerManager;
        private readonly IPcBuildManager _buildManager;
        private readonly IReviewManager _reviewManager;
        private readonly ILogger<MarketplaceController> _logger;

        public MarketplaceController(
            IComponentManager componentManager,
            ICategoryManager categoryManager,
            IManufacturerManager manufacturerManager,
            IPcBuildManager buildManager,
            IReviewManager reviewManager,
            ILogger<MarketplaceController> logger)
        {
            _componentManager = componentManager;
            _categoryManager = categoryManager;
            _manufacturerManager = manufacturerManager;
            _buildManager = buildManager;
            _reviewManager = reviewManager;
            _logger = logger;
        }

        [AllowAnonymous]
        [Route("marketplace")]
        [Route("marketplace/{categorySlug?}")]
        public async Task<IActionResult> Index(ComponentFilterDto filter, string? categorySlug = null)
        {
            if (!string.IsNullOrEmpty(categorySlug))
            {
                filter.CategorySlug = categorySlug;
            }

            var categories = await _categoryManager.GetAllCategoriesAsync();
            var manufacturers = await _manufacturerManager.GetAllManufacturersAsync();
            var pagedComponents = await _componentManager.GetFilteredComponentsAsync(filter);

            var viewModel = new CatalogViewModel
            {
                PagedComponents = pagedComponents,
                Categories = categories,
                Manufacturers = manufacturers,
                Filter = filter
            };

            return View(viewModel);
        }

        [AllowAnonymous]
        [Route("marketplace/parts/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var component = await _componentManager.GetComponentDetailsByIdAsync(id);
            if (component == null)
            {
                TempData["ErrorMessage"] = "The requested hardware component was not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(component);
        }

        [AllowAnonymous]
        [Route("marketplace/compare")]
        public async Task<IActionResult> Compare(string? ids = null, string? category = null, int? c1 = null, int? c2 = null, int? c3 = null, int? c4 = null)
        {
            var idList = new List<int>();
            if (!string.IsNullOrWhiteSpace(ids))
            {
                foreach (var part in ids.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    if (int.TryParse(part.Trim(), out var parsedId))
                    {
                        idList.Add(parsedId);
                    }
                }
            }

            if (c1.HasValue) idList.Add(c1.Value);
            if (c2.HasValue) idList.Add(c2.Value);
            if (c3.HasValue) idList.Add(c3.Value);
            if (c4.HasValue) idList.Add(c4.Value);

            idList = idList.Distinct().Take(4).ToList();

            var categories = await _categoryManager.GetAllCategoriesAsync();
            var targetSlug = category ?? "gpu";

            if (idList.Any() && string.IsNullOrEmpty(category))
            {
                var firstComp = await _componentManager.GetComponentByIdAsync(idList.First());
                if (firstComp != null && !string.IsNullOrEmpty(firstComp.CategorySlug))
                {
                    targetSlug = firstComp.CategorySlug;
                }
            }

            var comparison = await _componentManager.CompareComponentsAsync(targetSlug, idList);
            var categoryComponents = await _componentManager.GetComponentsByCategorySlugAsync(targetSlug);

            var viewModel = new ComponentComparisonPageViewModel
            {
                Comparison = comparison,
                Categories = categories,
                AvailableCategoryComponents = categoryComponents,
                ActiveCategorySlug = targetSlug
            };

            return View(viewModel);
        }

        [AllowAnonymous]
        [Route("marketplace/community")]
        public async Task<IActionResult> Community(int page = 1, string? search = null)
        {
            var publicBuilds = await _buildManager.GetPublicBuildsAsync(page, 9, search);
            ViewBag.CurrentSearch = search;
            return View(publicBuilds);
        }

        [AllowAnonymous]
        [Route("builds/{shareCode}")]
        public async Task<IActionResult> BuildDetails(string shareCode)
        {
            if (string.IsNullOrWhiteSpace(shareCode))
            {
                return RedirectToAction(nameof(Community));
            }

            var build = await _buildManager.GetBuildByShareCodeAsync(shareCode);
            if (build == null)
            {
                TempData["ErrorMessage"] = "The requested PC build could not be found or is private.";
                return RedirectToAction(nameof(Community));
            }

            return View(build);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("marketplace/parts/{id:int}/review")]
        public async Task<IActionResult> AddReview(ComponentReviewCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill in a valid rating (1-5 stars).";
                return RedirectToAction(nameof(Details), new { id = dto.ComponentId });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous";
            var userName = User.Identity?.Name ?? "Verified Builder";

            await _reviewManager.AddReviewAsync(dto, userId, userName);
            TempData["SuccessMessage"] = "Your review has been published!";
            return RedirectToAction(nameof(Details), new { id = dto.ComponentId });
        }

        // =========================================================================
        // AJAX APIs for Non-Intrusive "Add to Build" Modal
        // =========================================================================

        [HttpGet]
        [Route("marketplace/api/user-builds")]
        public async Task<IActionResult> ApiGetUserBuilds()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "Sign in to view your builds." });
            }

            var userBuilds = await _buildManager.GetUserBuildsAsync(userId);
            return Json(userBuilds.Select(b => new
            {
                id = b.Id,
                buildName = b.BuildName,
                totalPrice = b.TotalPrice,
                totalWattage = b.TotalWattage,
                itemCount = b.ItemCount
            }));
        }

        [HttpPost]
        [Route("marketplace/api/add-part-to-build")]
        public async Task<IActionResult> ApiAddPartToBuild([FromBody] AddPartRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { success = false, message = "Sign in required." });
            }

            var build = await _buildManager.GetBuildByIdAsync(request.BuildId);
            if (build == null)
            {
                return NotFound(new { success = false, message = "Build not found." });
            }

            var component = await _componentManager.GetComponentByIdAsync(request.ComponentId);
            if (component == null)
            {
                return NotFound(new { success = false, message = "Component not found." });
            }

            // Map slot type based on category slug
            var slotType = GetSlotTypeFromCategorySlug(component.CategorySlug);

            // Reconstruct updated build item list
            var updatedItems = build.Items
                .Where(i => i.SlotType != slotType) // Replace existing in same slot
                .Select(i => new BuildItemAddDto
                {
                    ComponentId = i.ComponentId,
                    SlotType = i.SlotType,
                    Quantity = i.Quantity
                })
                .ToList();

            updatedItems.Add(new BuildItemAddDto
            {
                ComponentId = component.Id,
                SlotType = slotType,
                Quantity = 1
            });

            var updateDto = new PcBuildUpdateDto
            {
                Id = build.Id,
                BuildName = build.BuildName,
                Description = build.Description,
                IsPublic = build.IsPublic,
                Items = updatedItems
            };

            await _buildManager.UpdateBuildAsync(updateDto, userId);
            return Json(new { success = true, message = $"Added {component.ModelName} to {build.BuildName}!" });
        }

        [HttpPost]
        [Route("marketplace/api/create-build-with-part")]
        public async Task<IActionResult> ApiCreateBuildWithPart([FromBody] CreateBuildWithPartRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { success = false, message = "Sign in required to save builds." });
            }

            var component = await _componentManager.GetComponentByIdAsync(request.ComponentId);
            if (component == null)
            {
                return NotFound(new { success = false, message = "Component not found." });
            }

            var slotType = GetSlotTypeFromCategorySlug(component.CategorySlug);

            var createDto = new PcBuildCreateDto
            {
                BuildName = string.IsNullOrWhiteSpace(request.BuildName) ? "Custom Rig" : request.BuildName,
                Description = "Created from Marketplace part selection.",
                IsPublic = false,
                Items = new List<BuildItemAddDto>
                {
                    new BuildItemAddDto
                    {
                        ComponentId = component.Id,
                        SlotType = slotType,
                        Quantity = 1
                    }
                }
            };

            var userName = User.Identity?.Name ?? "AssembleX Builder";
            var created = await _buildManager.CreateBuildAsync(createDto, userId, userName);
            return Json(new { success = true, buildId = created.Id, shareCode = created.ShareCode });
        }

        private static ComponentSlotType GetSlotTypeFromCategorySlug(string categorySlug)
        {
            return (categorySlug ?? "").ToLowerInvariant() switch
            {
                "cpu" => ComponentSlotType.Cpu,
                "motherboard" => ComponentSlotType.Motherboard,
                "gpu" => ComponentSlotType.Gpu,
                "ram" => ComponentSlotType.Ram,
                "storage" => ComponentSlotType.Storage,
                "power-supply" => ComponentSlotType.PowerSupply,
                "case" => ComponentSlotType.Case,
                "cpu-cooler" => ComponentSlotType.CpuCooler,
                _ => ComponentSlotType.Accessory
            };
        }

        public class AddPartRequest
        {
            public int BuildId { get; set; }
            public int ComponentId { get; set; }
        }

        public class CreateBuildWithPartRequest
        {
            public string BuildName { get; set; } = string.Empty;
            public int ComponentId { get; set; }
        }
    }
}
