using System.Diagnostics;
using AssembleX.Services.Interfaces;
using AssembleX.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssembleX.Web.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        private readonly ICategoryManager _categoryManager;
        private readonly IComponentManager _componentManager;
        private readonly IPcBuildManager _buildManager;
        private readonly IReportManager _reportManager;
        private readonly ILogger<HomeController> _logger;

        public HomeController(
            ICategoryManager categoryManager,
            IComponentManager componentManager,
            IPcBuildManager buildManager,
            IReportManager reportManager,
            ILogger<HomeController> logger)
        {
            _categoryManager = categoryManager;
            _componentManager = componentManager;
            _buildManager = buildManager;
            _reportManager = reportManager;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryManager.GetAllCategoriesAsync();
            var featured = await _componentManager.GetFeaturedComponentsAsync(6);
            var trending = await _buildManager.GetPublicBuildsAsync(1, 4);
            var metrics = await _reportManager.GetDashboardMetricsAsync();

            var viewModel = new HomeViewModel
            {
                Categories = categories,
                FeaturedComponents = featured,
                TrendingBuilds = trending.Items,
                TotalComponents = metrics.TotalComponents,
                TotalBuilds = metrics.TotalBuilds,
                TotalUsers = metrics.TotalUsers
            };

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
