using AssembleX.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AssembleX.Services.BackgroundJobs
{
    public class BuildStatsBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<BuildStatsBackgroundService> _logger;

        public BuildStatsBackgroundService(
            IServiceProvider serviceProvider,
            ILogger<BuildStatsBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("AssembleX BuildStatsBackgroundService started successfully.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var reportManager = scope.ServiceProvider.GetRequiredService<IReportManager>();
                        var metrics = await reportManager.GetDashboardMetricsAsync();

                        _logger.LogInformation(
                            "Background Stats Aggregation: {TotalComponents} active components, {TotalBuilds} user builds (Avg Price: ${AvgPrice:F2}, Avg Wattage: {AvgWattage}W).",
                            metrics.TotalComponents,
                            metrics.TotalBuilds,
                            metrics.AverageBuildPrice,
                            metrics.AverageBuildWattage);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred during scheduled background stats aggregation.");
                }

                // Run every 30 minutes (COMP420 background job standard)
                await Task.Delay(TimeSpan.FromMinutes(30), stoppingToken);
            }

            _logger.LogInformation("AssembleX BuildStatsBackgroundService is stopping.");
        }
    }
}
