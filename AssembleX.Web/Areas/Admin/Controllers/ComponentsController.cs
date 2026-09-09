using AssembleX.Core.DTOs;
using AssembleX.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AssembleX.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "RequireStaffRole")]
    public class ComponentsController : Controller
    {
        private readonly IComponentManager _componentManager;
        private readonly ICategoryManager _categoryManager;
        private readonly IManufacturerManager _manufacturerManager;

        public ComponentsController(
            IComponentManager componentManager,
            ICategoryManager categoryManager,
            IManufacturerManager manufacturerManager)
        {
            _componentManager = componentManager;
            _categoryManager = categoryManager;
            _manufacturerManager = manufacturerManager;
        }

        public async Task<IActionResult> Index([FromQuery] ComponentFilterDto filter)
        {
            filter.PageSize = 20;
            var paged = await _componentManager.GetFilteredComponentsAsync(filter);
            ViewBag.Categories = await _categoryManager.GetAllCategoriesAsync();
            return View(paged);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateDropdowns();
            return View(new ComponentCreateDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ComponentCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns();
                return View(dto);
            }

            var created = await _componentManager.CreateComponentAsync(dto);
            TempData["SuccessMessage"] = $"Component '{created.ModelName}' created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var component = await _componentManager.GetComponentByIdAsync(id);
            if (component == null) return NotFound();

            await PopulateDropdowns();

            var updateDto = new ComponentUpdateDto
            {
                Id = component.Id,
                CategoryId = component.CategoryId,
                ManufacturerId = component.ManufacturerId,
                ModelName = component.ModelName,
                PartNumber = component.PartNumber,
                BasePrice = component.BasePrice,
                EstimatedWattage = component.EstimatedWattage,
                Socket = component.Socket,
                FormFactor = component.FormFactor,
                SpecificationsJson = component.SpecificationsJson,
                ImageUrl = component.ImageUrl,
                IsActive = component.IsActive
            };

            return View(updateDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ComponentUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns();
                return View(dto);
            }

            await _componentManager.UpdateComponentAsync(dto);
            TempData["SuccessMessage"] = "Component updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var component = await _componentManager.GetComponentDetailsByIdAsync(id);
            if (component == null) return NotFound();
            return View(component);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _componentManager.DeleteComponentAsync(id);
            TempData["SuccessMessage"] = "Component deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdowns()
        {
            var categories = await _categoryManager.GetAllCategoriesAsync();
            var manufacturers = await _manufacturerManager.GetAllManufacturersAsync();

            ViewBag.CategoriesList = new SelectList(categories, "Id", "Name");
            ViewBag.ManufacturersList = new SelectList(manufacturers, "Id", "Name");
        }
    }
}
