using System.Security.Claims;
using AssembleX.Core.DTOs;
using AssembleX.Core.Enums;
using AssembleX.Services.Interfaces;
using AssembleX.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AssembleX.Web.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IPcBuildManager _buildManager;
        private readonly IComponentManager _componentManager;
        private readonly ICategoryManager _categoryManager;
        private readonly IReviewManager _reviewManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly IAiBuildAssistantService _aiBuildAssistant;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(
            IPcBuildManager buildManager,
            IComponentManager componentManager,
            ICategoryManager categoryManager,
            IReviewManager reviewManager,
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            IAiBuildAssistantService aiBuildAssistant,
            ILogger<DashboardController> logger)
        {
            _buildManager = buildManager;
            _componentManager = componentManager;
            _categoryManager = categoryManager;
            _reviewManager = reviewManager;
            _userManager = userManager;
            _signInManager = signInManager;
            _aiBuildAssistant = aiBuildAssistant;
            _logger = logger;
        }

        // =========================================================================
        // 1. Dashboard Root & My Builds
        // =========================================================================

        [Route("dashboard")]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(Builds));
        }

        [Route("dashboard/builder")]
        public IActionResult BuilderShortcut()
        {
            return RedirectToAction(nameof(Builds), new { openWizard = true });
        }

        [Route("dashboard/builds")]
        public async Task<IActionResult> Builds(bool openWizard = false, bool fromCart = false)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var builds = await _buildManager.GetUserBuildsAsync(userId);

            ViewBag.OpenWizard = openWizard || fromCart;
            ViewBag.FromCart = fromCart;
            return View(builds);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("dashboard/builds/create-wizard")]
        public async Task<IActionResult> CreateBuildWizard(string buildName, string? description, bool isPublic = false)
        {
            if (string.IsNullOrWhiteSpace(buildName))
            {
                buildName = "Custom Rig " + DateTime.UtcNow.ToString("MMM dd, yyyy");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userName = User.Identity?.Name ?? "AssembleX Builder";

            var createDto = new PcBuildCreateDto
            {
                BuildName = buildName.Trim(),
                Description = description?.Trim(),
                IsPublic = isPublic,
                Items = new List<BuildItemAddDto>()
            };

            var created = await _buildManager.CreateBuildAsync(createDto, userId, userName);
            TempData["SuccessMessage"] = $"Created PC Build '{created.BuildName}'! Add your components below.";
            return RedirectToAction(nameof(Editor), new { id = created.Id });
        }

        // =========================================================================
        // 2. Build Studio & Editor Mode
        // =========================================================================

        [Route("dashboard/builds/{id:int}")]
        public async Task<IActionResult> Editor(int id)
        {
            var viewModel = await GetBuilderViewModelAsync(id);
            if (viewModel == null)
            {
                TempData["ErrorMessage"] = "Build not found.";
                return RedirectToAction(nameof(Builds));
            }
            return View(viewModel);
        }

        private async Task<BuilderViewModel?> GetBuilderViewModelAsync(int id)
        {
            var build = await _buildManager.GetBuildByIdAsync(id);
            if (build == null) return null;

            var defaultSlots = new List<BuilderSlotModel>
            {
                new BuilderSlotModel { SlotType = ComponentSlotType.Cpu, Title = "Processor (CPU)", CategorySlug = "cpu", IconClass = "bi-cpu", IsRequired = true },
                new BuilderSlotModel { SlotType = ComponentSlotType.Motherboard, Title = "Motherboard", CategorySlug = "motherboard", IconClass = "bi-diagram-3", IsRequired = true },
                new BuilderSlotModel { SlotType = ComponentSlotType.Gpu, Title = "Graphics Card (GPU)", CategorySlug = "gpu", IconClass = "bi-display", IsRequired = false },
                new BuilderSlotModel { SlotType = ComponentSlotType.Ram, Title = "Memory (RAM)", CategorySlug = "ram", IconClass = "bi-memory", IsRequired = true },
                new BuilderSlotModel { SlotType = ComponentSlotType.Storage, Title = "Storage (SSD/NVMe)", CategorySlug = "storage", IconClass = "bi-hdd-network", IsRequired = true },
                new BuilderSlotModel { SlotType = ComponentSlotType.PowerSupply, Title = "Power Supply (PSU)", CategorySlug = "power-supply", IconClass = "bi-lightning-charge", IsRequired = true },
                new BuilderSlotModel { SlotType = ComponentSlotType.Case, Title = "PC Case / Chassis", CategorySlug = "case", IconClass = "bi-box", IsRequired = true },
                new BuilderSlotModel { SlotType = ComponentSlotType.CpuCooler, Title = "CPU Cooler", CategorySlug = "cpu-cooler", IconClass = "bi-snow", IsRequired = false }
            };

            var viewModel = new BuilderViewModel
            {
                BuildId = build.Id,
                BuildName = build.BuildName,
                Description = build.Description,
                IsPublic = build.IsPublic,
                ShareCode = build.ShareCode,
                Slots = defaultSlots
            };

            foreach (var item in build.Items)
            {
                var slot = viewModel.Slots.FirstOrDefault(s => s.SlotType == item.SlotType);
                if (slot != null)
                {
                    slot.SelectedComponent = new ComponentSummaryDto
                    {
                        Id = item.ComponentId,
                        ModelName = item.ComponentModelName,
                        BasePrice = item.UnitPriceAtAddition,
                        EstimatedWattage = item.EstimatedWattage,
                        ImageUrl = item.ImageUrl,
                        Socket = item.Socket,
                        FormFactor = item.FormFactor,
                        CategoryName = item.CategoryName,
                        CategorySlug = item.CategorySlug,
                        ManufacturerName = item.ManufacturerName
                    };
                    slot.Quantity = item.Quantity;
                }
            }

            return viewModel;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("dashboard/builds/duplicate/{id:int}")]
        public async Task<IActionResult> Duplicate(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userName = User.Identity?.Name ?? "AssembleX Builder";

            var duplicate = await _buildManager.DuplicateBuildAsync(id, userId, userName);
            TempData["SuccessMessage"] = $"Build duplicated successfully as '{duplicate.BuildName}'.";
            return RedirectToAction(nameof(Editor), new { id = duplicate.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("dashboard/builds/delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await _buildManager.DeleteBuildAsync(id, userId);
            TempData["SuccessMessage"] = "Build deleted successfully.";
            return RedirectToAction(nameof(Builds));
        }

        // =========================================================================
        // 3. Split-Screen Rig Comparison
        // =========================================================================

        [Route("dashboard/builds/{id:int}/compare")]
        public async Task<IActionResult> Compare(int id, int? compareWithId = null)
        {
            var primaryBuild = await _buildManager.GetBuildByIdAsync(id);
            if (primaryBuild == null)
            {
                TempData["ErrorMessage"] = "Primary build not found.";
                return RedirectToAction(nameof(Builds));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var userBuilds = await _buildManager.GetUserBuildsAsync(userId);
            var publicBuilds = await _buildManager.GetPublicBuildsAsync(1, 50);

            ViewBag.PrimaryBuild = primaryBuild;
            ViewBag.UserBuilds = userBuilds.Where(b => b.Id != id).ToList();
            ViewBag.PublicBuilds = publicBuilds.Items.Where(b => b.Id != id).ToList();

            if (compareWithId.HasValue)
            {
                try
                {
                    var comparison = await _buildManager.CompareBuildsAsync(id, compareWithId.Value);
                    return View(comparison);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to compare builds {B1} and {B2}", id, compareWithId.Value);
                    TempData["ErrorMessage"] = "Could not load the second build for comparison.";
                }
            }

            return View((BuildComparisonDto?)null);
        }

        // =========================================================================
        // 4. Browse Public Builds (Community Gallery in Dashboard)
        // =========================================================================

        [Route("dashboard/community")]
        public async Task<IActionResult> Community(int page = 1, string? search = null)
        {
            var publicBuilds = await _buildManager.GetPublicBuildsAsync(page, 9, search);
            ViewBag.CurrentSearch = search;
            return View(publicBuilds);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("dashboard/community/clone")]
        public async Task<IActionResult> CloneCommunityBuild(int buildId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userName = User.Identity?.Name ?? "AssembleX Builder";

            var duplicate = await _buildManager.DuplicateBuildAsync(buildId, userId, userName);
            TempData["SuccessMessage"] = $"Cloned '{duplicate.BuildName}' to your personal collection!";
            return RedirectToAction(nameof(Editor), new { id = duplicate.Id });
        }

        // =========================================================================
        // 5. My Reviews Manager
        // =========================================================================

        [Route("dashboard/reviews")]
        public async Task<IActionResult> Reviews()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var userReviews = await _reviewManager.GetUserReviewsAsync(userId);
            return View(userReviews);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("dashboard/reviews/delete")]
        public async Task<IActionResult> DeleteReview(int reviewId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await _reviewManager.DeleteReviewAsync(reviewId, userId);
            TempData["SuccessMessage"] = "Review deleted successfully.";
            return RedirectToAction(nameof(Reviews));
        }

        // =========================================================================
        // 6. Account Settings & Security
        // =========================================================================

        [Route("dashboard/settings")]
        public async Task<IActionResult> Settings()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var roles = await _userManager.GetRolesAsync(user);

            var model = new ProfileViewModel
            {
                Username = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                Roles = roles.ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("dashboard/settings/change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please provide valid password details.";
                return RedirectToAction(nameof(Settings));
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);
                TempData["SuccessMessage"] = "Password updated successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = string.Join("; ", result.Errors.Select(e => e.Description));
            }

            return RedirectToAction(nameof(Settings));
        }

        // =========================================================================
        // 7. Studio Live AJAX APIs
        // =========================================================================

        [HttpPost]
        [Route("dashboard/api/save-build-live")]
        public async Task<IActionResult> ApiSaveBuildLive([FromBody] PcBuildUpdateDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await _buildManager.UpdateBuildAsync(dto, userId);

            var updatedBuild = await _buildManager.GetBuildByIdAsync(dto.Id);
            return Json(new
            {
                success = true,
                totalPrice = updatedBuild?.TotalPrice ?? 0,
                totalWattage = updatedBuild?.TotalWattage ?? 0,
                isPublic = updatedBuild?.IsPublic ?? false,
                shareCode = updatedBuild?.ShareCode
            });
        }

        [HttpPost]
        [Route("dashboard/api/ai-chat")]
        public async Task<IActionResult> ApiAiChat([FromBody] AiBuildChatRequestDto dto)
        {
            if (dto == null || dto.BuildId <= 0 || string.IsNullOrWhiteSpace(dto.UserPrompt))
            {
                return BadRequest(new { success = false, errorMessage = "Please provide a valid build ID and message." });
            }

            var result = await _aiBuildAssistant.ProcessBuildQueryAsync(dto.BuildId, dto.UserPrompt.Trim());
            return Json(result);
        }
    }
}
