using System.Net.Http;
using System.Text.Json;
using AssembleX.Core.DTOs;
using AssembleX.Core.DTOs.Common;
using AssembleX.Core.Enums;
using AssembleX.Services.Interfaces;
using AssembleX.Services.Managers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using Xunit.Abstractions;

namespace AssembleX.Tests.Managers
{
    public class AiBuildAssistantServiceTests
    {
        private readonly ITestOutputHelper _output;
        private readonly Mock<IPcBuildManager> _buildManagerMock = new();
        private readonly Mock<IComponentManager> _componentManagerMock = new();
        private readonly Mock<ILogger<AiBuildAssistantService>> _loggerMock = new();
        private readonly Mock<IConfiguration> _configMock = new();

        public AiBuildAssistantServiceTests(ITestOutputHelper output)
        {
            _output = output;
        }

        [Fact]
        public async Task ProcessBuildQueryAsync_WithRealGeminiKey_ShouldReturnValidRecommendationAndChanges()
        {
            // Arrange: 1. Locate GEMINI_API_KEY from AssembleX.Web's UserSecretsId
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var secretsPath = Path.Combine(appData, "Microsoft", "UserSecrets", "5bd0e0ab-4381-4f47-b079-468b41290301", "secrets.json");
            string? apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");

            if (File.Exists(secretsPath))
            {
                var json = File.ReadAllText(secretsPath);
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("GEMINI_API_KEY", out var k))
                {
                    apiKey = k.GetString();
                }
            }

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                _output.WriteLine("GEMINI_API_KEY not found in secrets. Skipping live API test.");
                return;
            }

            _output.WriteLine($"Using Key prefix: {apiKey.Substring(0, Math.Min(6, apiKey.Length))}...");

            _configMock.Setup(c => c["GEMINI_API_KEY"]).Returns(apiKey);
            _configMock.Setup(c => c["AiAssistant:Model"]).Returns("gemini-3.1-flash-lite");

            // Mock PC Build with actual parts
            var mockBuild = new PcBuildDto
            {
                Id = 10,
                BuildName = "Test Gaming Rig",
                TotalPrice = 750.00m,
                TotalWattage = 350,
                Items = new List<BuildItemDto>
                {
                    new BuildItemDto
                    {
                        SlotType = ComponentSlotType.Cpu,
                        ComponentId = 101,
                        ComponentModelName = "Intel Core i5-12400F",
                        UnitPriceAtAddition = 135.00m,
                        EstimatedWattage = 65,
                        Socket = "LGA1700"
                    },
                    new BuildItemDto
                    {
                        SlotType = ComponentSlotType.Gpu,
                        ComponentId = 201,
                        ComponentModelName = "NVIDIA GeForce RTX 3060 12GB",
                        UnitPriceAtAddition = 289.99m,
                        EstimatedWattage = 170
                    },
                    new BuildItemDto
                    {
                        SlotType = ComponentSlotType.PowerSupply,
                        ComponentId = 301,
                        ComponentModelName = "Corsair CV650 650W",
                        UnitPriceAtAddition = 69.99m,
                        EstimatedWattage = 650
                    }
                }
            };

            _buildManagerMock.Setup(b => b.GetBuildByIdAsync(10))
                .ReturnsAsync(mockBuild);

            // Mock Component Candidates
            _componentManagerMock.Setup(c => c.GetFilteredComponentsAsync(It.IsAny<ComponentFilterDto>()))
                .ReturnsAsync(new PagedResult<ComponentSummaryDto>
                {
                    Items = new List<ComponentSummaryDto>
                    {
                        new ComponentSummaryDto
                        {
                            Id = 202,
                            ModelName = "NVIDIA GeForce RTX 4070 Super 12GB",
                            CategorySlug = "gpu",
                            ManufacturerName = "NVIDIA",
                            BasePrice = 599.99m,
                            EstimatedWattage = 220
                        },
                        new ComponentSummaryDto
                        {
                            Id = 203,
                            ModelName = "AMD Radeon RX 7800 XT 16GB",
                            CategorySlug = "gpu",
                            ManufacturerName = "AMD",
                            BasePrice = 499.99m,
                            EstimatedWattage = 263
                        }
                    },
                    TotalCount = 2,
                    PageNumber = 1,
                    PageSize = 3
                });

            using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };

            var service = new AiBuildAssistantService(
                _buildManagerMock.Object,
                _componentManagerMock.Object,
                _configMock.Object,
                httpClient,
                _loggerMock.Object);

            // Act: Call the real backend method with a user prompt
            var result = await service.ProcessBuildQueryAsync(10, "Recommend a GPU upgrade for 1440p high refresh rate gaming.");

            // Assert
            _output.WriteLine($"[TEST RESULT] Success: {result.Success}");
            _output.WriteLine($"[TEST RESULT] Reply:\n{result.Reply}");
            _output.WriteLine($"[TEST RESULT] Changes Count: {result.Changes?.Count ?? 0}");

            Assert.NotNull(result);
            Assert.True(result.Success, $"AI Query failed with error: {result.ErrorMessage}");
            Assert.False(string.IsNullOrWhiteSpace(result.Reply));
            Assert.NotNull(result.Changes);
            Assert.NotEmpty(result.Changes);
        }
    }
}
