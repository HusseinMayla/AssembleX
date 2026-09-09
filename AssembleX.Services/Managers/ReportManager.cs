using System.Text;
using AssembleX.Core.DTOs;
using AssembleX.Core.Entities;
using AssembleX.Core.Interfaces;
using AssembleX.Infrastructure.Data;
using AssembleX.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AssembleX.Services.Managers
{
    public class ReportManager : IReportManager
    {
        private readonly IRepository<Component, ApplicationDbContext> _componentRepo;
        private readonly IRepository<Category, ApplicationDbContext> _categoryRepo;
        private readonly IRepository<Manufacturer, ApplicationDbContext> _manufacturerRepo;
        private readonly IRepository<PcBuild, ApplicationDbContext> _buildRepo;
        private readonly IRepository<BuildItem, ApplicationDbContext> _buildItemRepo;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ILogger<ReportManager> _logger;

        public ReportManager(
            IRepository<Component, ApplicationDbContext> componentRepo,
            IRepository<Category, ApplicationDbContext> categoryRepo,
            IRepository<Manufacturer, ApplicationDbContext> manufacturerRepo,
            IRepository<PcBuild, ApplicationDbContext> buildRepo,
            IRepository<BuildItem, ApplicationDbContext> buildItemRepo,
            UserManager<IdentityUser> userManager,
            ILogger<ReportManager> logger)
        {
            _componentRepo = componentRepo;
            _categoryRepo = categoryRepo;
            _manufacturerRepo = manufacturerRepo;
            _buildRepo = buildRepo;
            _buildItemRepo = buildItemRepo;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<DashboardMetricsDto> GetDashboardMetricsAsync()
        {
            var totalComponents = await _componentRepo.GetAll(asNoTracking: true).CountAsync(c => c.IsActive);
            var totalCategories = await _categoryRepo.GetAll(asNoTracking: true).CountAsync();
            var totalManufacturers = await _manufacturerRepo.GetAll(asNoTracking: true).CountAsync();
            var totalBuilds = await _buildRepo.GetAll(asNoTracking: true).CountAsync();
            var publicBuilds = await _buildRepo.GetAll(asNoTracking: true).CountAsync(b => b.IsPublic);
            var totalUsers = await _userManager.Users.CountAsync();

            var avgPrice = totalBuilds > 0 ? await _buildRepo.GetAll(asNoTracking: true).AverageAsync(b => b.TotalPrice) : 0;
            var avgWattage = totalBuilds > 0 ? (int)await _buildRepo.GetAll(asNoTracking: true).AverageAsync(b => b.TotalWattage) : 0;

            // Popular Components
            var topComponents = await _buildItemRepo.GetAll(asNoTracking: true)
                .Include(bi => bi.Component)
                    .ThenInclude(c => c.Category)
                .GroupBy(bi => new { bi.ComponentId, bi.Component.ModelName, CategoryName = bi.Component.Category.Name, bi.Component.BasePrice })
                .Select(g => new PopularComponentMetricDto
                {
                    ComponentId = g.Key.ComponentId,
                    ModelName = g.Key.ModelName,
                    CategoryName = g.Key.CategoryName,
                    BasePrice = g.Key.BasePrice,
                    TimesUsedInBuilds = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(x => x.TimesUsedInBuilds)
                .Take(5)
                .ToListAsync();

            // Category Distribution
            var categoryDistribution = await _categoryRepo.GetAll(asNoTracking: true)
                .Include(c => c.Components)
                .Select(c => new CategoryDistributionDto
                {
                    CategoryName = c.Name,
                    ComponentCount = c.Components.Count(x => x.IsActive),
                    AverageCategoryPrice = c.Components.Any(x => x.IsActive)
                        ? c.Components.Where(x => x.IsActive).Average(x => x.BasePrice)
                        : 0
                })
                .OrderByDescending(c => c.ComponentCount)
                .ToListAsync();

            // Recent Builds
            var recentBuilds = await _buildRepo.GetAll(asNoTracking: true)
                .OrderByDescending(b => b.CreatedAtUtc)
                .Take(5)
                .Select(b => new RecentBuildMetricDto
                {
                    Id = b.Id,
                    BuildName = b.BuildName,
                    UserDisplayName = b.UserDisplayName,
                    TotalPrice = b.TotalPrice,
                    TotalWattage = b.TotalWattage,
                    CreatedAtUtc = b.CreatedAtUtc
                })
                .ToListAsync();

            return new DashboardMetricsDto
            {
                TotalComponents = totalComponents,
                TotalCategories = totalCategories,
                TotalManufacturers = totalManufacturers,
                TotalBuilds = totalBuilds,
                PublicBuildsCount = publicBuilds,
                TotalUsers = totalUsers,
                AverageBuildPrice = Math.Round(avgPrice, 2),
                AverageBuildWattage = avgWattage,
                TopComponentsInBuilds = topComponents,
                CategoryDistribution = categoryDistribution,
                RecentBuilds = recentBuilds
            };
        }

        public async Task<byte[]> ExportComponentsCsvAsync()
        {
            var components = await _componentRepo.GetAll(asNoTracking: true)
                .Include(c => c.Category)
                .Include(c => c.Manufacturer)
                .OrderBy(c => c.Category.Name)
                .ThenBy(c => c.ModelName)
                .ToListAsync();

            var sb = new StringBuilder();
            sb.AppendLine("ID,Category,Manufacturer,ModelName,PartNumber,BasePrice,EstimatedWattage,Socket,FormFactor,IsActive,CreatedAtUtc");

            foreach (var c in components)
            {
                var cleanModel = EscapeCsv(c.ModelName);
                var cleanPart = EscapeCsv(c.PartNumber ?? "");
                var cleanSocket = EscapeCsv(c.Socket ?? "");
                var cleanForm = EscapeCsv(c.FormFactor ?? "");
                sb.AppendLine($"{c.Id},\"{c.Category.Name}\",\"{c.Manufacturer.Name}\",\"{cleanModel}\",\"{cleanPart}\",{c.BasePrice:F2},{c.EstimatedWattage},\"{cleanSocket}\",\"{cleanForm}\",{c.IsActive},{c.CreatedAtUtc:yyyy-MM-dd HH:mm:ss}");
            }

            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        public async Task<byte[]> ExportBuildsCsvAsync()
        {
            var builds = await _buildRepo.GetAll(asNoTracking: true)
                .Include(b => b.BuildItems)
                .OrderByDescending(b => b.CreatedAtUtc)
                .ToListAsync();

            var sb = new StringBuilder();
            sb.AppendLine("ID,ShareCode,BuildName,Creator,IsPublic,TotalPrice,TotalWattage,ItemCount,PerformanceTier,CreatedAtUtc");

            foreach (var b in builds)
            {
                var cleanName = EscapeCsv(b.BuildName);
                var cleanUser = EscapeCsv(b.UserDisplayName ?? "Anonymous");
                sb.AppendLine($"{b.Id},{b.ShareCode},\"{cleanName}\",\"{cleanUser}\",{b.IsPublic},{b.TotalPrice:F2},{b.TotalWattage},{b.BuildItems.Count},{b.EstimatedPerformanceTier},{b.CreatedAtUtc:yyyy-MM-dd HH:mm:ss}");
            }

            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        private static string EscapeCsv(string value)
        {
            return value.Replace("\"", "\"\"");
        }
    }
}
