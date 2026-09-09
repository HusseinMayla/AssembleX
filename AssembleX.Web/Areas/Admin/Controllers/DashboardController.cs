using AssembleX.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssembleX.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "RequireStaffRole")]
    public class DashboardController : Controller
    {
        private readonly IReportManager _reportManager;

        public DashboardController(IReportManager reportManager)
        {
            _reportManager = reportManager;
        }

        public async Task<IActionResult> Index()
        {
            var metrics = await _reportManager.GetDashboardMetricsAsync();
            return View(metrics);
        }
    }
}
