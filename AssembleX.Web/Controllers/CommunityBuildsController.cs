using AssembleX.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssembleX.Web.Controllers
{
    [AllowAnonymous]
    public class CommunityBuildsController : Controller
    {
        private readonly IPcBuildManager _buildManager;

        public CommunityBuildsController(IPcBuildManager buildManager)
        {
            _buildManager = buildManager;
        }

        public async Task<IActionResult> Index(int page = 1, string? search = null)
        {
            var pagedBuilds = await _buildManager.GetPublicBuildsAsync(page, 9, search);
            ViewBag.SearchTerm = search;
            return View(pagedBuilds);
        }

        public async Task<IActionResult> Details(string shareCode)
        {
            if (string.IsNullOrWhiteSpace(shareCode))
            {
                return NotFound();
            }

            var build = await _buildManager.GetBuildByShareCodeAsync(shareCode);
            if (build == null)
            {
                return NotFound();
            }

            return View(build);
        }
    }
}
