using AssembleX.Core.Entities;
using AssembleX.Infrastructure.Data;
using AssembleX.Services.Scraper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace AssembleX.Tests.Managers
{
    public class HardwareScraperServiceTests
    {
        [Fact]
        public async Task SyncAllRetailerPricesAsync_ShouldUpdateListingsAndReturnProcessedCount()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "ScraperTestDb_" + Guid.NewGuid().ToString())
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                var category = new Category { Id = 1, Name = "GPU", Slug = "gpu" };
                var manufacturer = new Manufacturer { Id = 1, Name = "NVIDIA", Slug = "nvidia" };
                var comp = new Component
                {
                    Id = 1,
                    ModelName = "RTX 4080 Super",
                    BasePrice = 999.99m,
                    Category = category,
                    Manufacturer = manufacturer,
                    IsActive = true
                };

                var listing = new RetailerListing
                {
                    Id = 1,
                    Component = comp,
                    ComponentId = comp.Id,
                    RetailerName = "Amazon",
                    ProductUrl = "https://amazon.com/test",
                    CurrentPrice = 999.99m,
                    IsInStock = true,
                    LastCheckedUtc = DateTime.UtcNow.AddDays(-1)
                };

                context.Categories.Add(category);
                context.Manufacturers.Add(manufacturer);
                context.Components.Add(comp);
                context.RetailerListings.Add(listing);
                await context.SaveChangesAsync();

                var loggerMock = new Mock<ILogger<HardwareScraperService>>();
                var sut = new HardwareScraperService(context, loggerMock.Object);

                // Act
                var result = await sut.SyncAllRetailerPricesAsync();

                // Assert
                Assert.Equal(1, result.TotalComponentsProcessed);
                Assert.Equal(1, result.TotalListingsUpdated);
                Assert.Equal(0, result.TotalErrors);
                Assert.True(result.TimestampUtc > DateTime.UtcNow.AddMinutes(-1));
            }
        }
    }
}
