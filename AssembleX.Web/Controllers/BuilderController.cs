using System.Security.Claims;
using AssembleX.Core.DTOs;
using AssembleX.Core.Enums;
using AssembleX.Services.Interfaces;
using AssembleX.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssembleX.Web.Controllers
{
    public class BuilderController : Controller
    {
        private readonly IPcBuildManager _buildManager;
        private readonly IComponentManager _componentManager;
        private readonly ICategoryManager _categoryManager;

        public BuilderController(
            IPcBuildManager buildManager,
            IComponentManager componentManager,
            ICategoryManager categoryManager)
        {
            _buildManager = buildManager;
            _componentManager = componentManager;
            _categoryManager = categoryManager;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index(int? editBuildId)
        {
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
                Slots = defaultSlots
            };

            if (editBuildId.HasValue)
            {
                var existingBuild = await _buildManager.GetBuildByIdAsync(editBuildId.Value);
                if (existingBuild != null)
                {
                    viewModel.BuildId = existingBuild.Id;
                    viewModel.BuildName = existingBuild.BuildName;
                    viewModel.Description = existingBuild.Description;
                    viewModel.IsPublic = existingBuild.IsPublic;

                    foreach (var item in existingBuild.Items)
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
                                ManufacturerName = item.ManufacturerName
                            };
                            slot.Quantity = item.Quantity;
                        }
                    }
                }
            }

            return View(viewModel);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> ApiGetSlotOptions(string categorySlug)
        {
            var components = await _componentManager.GetComponentsByCategorySlugAsync(categorySlug);
            return Json(components);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save([FromBody] PcBuildCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.BuildName))
            {
                return BadRequest(new { success = false, message = "Build name is required." });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userName = User.Identity?.Name ?? "AssembleX Builder";

            var createdBuild = await _buildManager.CreateBuildAsync(dto, userId, userName);
            return Json(new { success = true, shareCode = createdBuild.ShareCode, buildId = createdBuild.Id });
        }
    }
}
