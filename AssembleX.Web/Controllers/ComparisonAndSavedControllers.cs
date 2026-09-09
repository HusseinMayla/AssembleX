using System.Security.Claims;
using AssembleX.Core.DTOs;
using AssembleX.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssembleX.Web.Controllers
{
    [AllowAnonymous]
    public class BuildComparisonController : Controller
    {
        private readonly IPcBuildManager _buildManager;

        public BuildComparisonController(IPcBuildManager buildManager)
        {
            _buildManager = buildManager;
        }

        public async Task<IActionResult> Index(int? b1, int? b2)
        {
            var publicBuilds = await _buildManager.GetPublicBuildsAsync(1, 100);
            ViewBag.AvailableBuilds = publicBuilds.Items;

            if (b1.HasValue && b2.HasValue)
            {
                try
                {
                    var comparison = await _buildManager.CompareBuildsAsync(b1.Value, b2.Value);
                    return View(comparison);
                }
                catch
                {
                    TempData["ErrorMessage"] = "Could not load one or both of the selected builds.";
                }
            }

            return View((BuildComparisonDto?)null);
        }
    }

    [Authorize]
    public class SavedBuildsController : Controller
    {
        private readonly IPcBuildManager _buildManager;

        public SavedBuildsController(IPcBuildManager buildManager)
        {
            _buildManager = buildManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var builds = await _buildManager.GetUserBuildsAsync(userId);
            return View(builds);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duplicate(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userName = User.Identity?.Name ?? "AssembleX Builder";

            var duplicate = await _buildManager.DuplicateBuildAsync(id, userId, userName);
            TempData["SuccessMessage"] = $"Build duplicated successfully as '{duplicate.BuildName}'.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await _buildManager.DeleteBuildAsync(id, userId);
            TempData["SuccessMessage"] = "Build deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
