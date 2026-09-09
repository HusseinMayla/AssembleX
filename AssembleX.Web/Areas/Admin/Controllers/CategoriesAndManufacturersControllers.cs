using AssembleX.Core.DTOs;
using AssembleX.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssembleX.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "RequireStaffRole")]
    public class CategoriesController : Controller
    {
        private readonly ICategoryManager _categoryManager;

        public CategoriesController(ICategoryManager categoryManager)
        {
            _categoryManager = categoryManager;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryManager.GetAllCategoriesAsync();
            return View(categories);
        }

        public IActionResult Create()
        {
            return View(new CategoryCreateDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryCreateDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            try
            {
                await _categoryManager.CreateCategoryAsync(dto);
                TempData["SuccessMessage"] = $"Category '{dto.Name}' created.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(dto);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var cat = await _categoryManager.GetCategoryByIdAsync(id);
            if (cat == null) return NotFound();

            var updateDto = new CategoryUpdateDto
            {
                Id = cat.Id,
                Name = cat.Name,
                Slug = cat.Slug,
                IconClass = cat.IconClass,
                Description = cat.Description,
                DisplayOrder = cat.DisplayOrder
            };

            return View(updateDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CategoryUpdateDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            try
            {
                await _categoryManager.UpdateCategoryAsync(dto);
                TempData["SuccessMessage"] = "Category updated.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(dto);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _categoryManager.DeleteCategoryAsync(id);
                TempData["SuccessMessage"] = "Category deleted.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }

    [Area("Admin")]
    [Authorize(Policy = "RequireStaffRole")]
    public class ManufacturersController : Controller
    {
        private readonly IManufacturerManager _manufacturerManager;

        public ManufacturersController(IManufacturerManager manufacturerManager)
        {
            _manufacturerManager = manufacturerManager;
        }

        public async Task<IActionResult> Index()
        {
            var manufacturers = await _manufacturerManager.GetAllManufacturersAsync();
            return View(manufacturers);
        }

        public IActionResult Create()
        {
            return View(new ManufacturerCreateDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ManufacturerCreateDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            try
            {
                await _manufacturerManager.CreateManufacturerAsync(dto);
                TempData["SuccessMessage"] = $"Manufacturer '{dto.Name}' created.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(dto);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var mfg = await _manufacturerManager.GetManufacturerByIdAsync(id);
            if (mfg == null) return NotFound();

            var updateDto = new ManufacturerUpdateDto
            {
                Id = mfg.Id,
                Name = mfg.Name,
                Slug = mfg.Slug,
                WebsiteUrl = mfg.WebsiteUrl,
                LogoUrl = mfg.LogoUrl,
                Country = mfg.Country
            };

            return View(updateDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ManufacturerUpdateDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            try
            {
                await _manufacturerManager.UpdateManufacturerAsync(dto);
                TempData["SuccessMessage"] = "Manufacturer updated.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(dto);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _manufacturerManager.DeleteManufacturerAsync(id);
                TempData["SuccessMessage"] = "Manufacturer deleted.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
