using System.Text.Json;
using AutoMapper;
using AssembleX.Core.DTOs;
using AssembleX.Core.Entities;
using AssembleX.Core.Interfaces;
using AssembleX.Infrastructure.Data;
using AssembleX.Services.Managers;
using AssembleX.Services.Mapping;
using AssembleX.Tests.Helpers;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace AssembleX.Tests.Managers
{
    public class ComponentManagerTests
    {
        private readonly Mock<IRepository<Component, ApplicationDbContext>> _compRepoMock = new();
        private readonly Mock<IRepository<Category, ApplicationDbContext>> _catRepoMock = new();
        private readonly Mock<IRepository<Manufacturer, ApplicationDbContext>> _mfgRepoMock = new();
        private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
        private readonly Mock<ILogger<ComponentManager>> _loggerMock = new();
        private readonly IMapper _mapper;
        private readonly ComponentManager _sut;

        public ComponentManagerTests()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
            _mapper = config.CreateMapper();

            _sut = new ComponentManager(
                _compRepoMock.Object,
                _catRepoMock.Object,
                _mfgRepoMock.Object,
                _unitOfWorkMock.Object,
                _mapper,
                _loggerMock.Object);
        }

        [Fact]
        public async Task GetComponentDetailsByIdAsync_ShouldReturnNull_WhenComponentNotFound()
        {
            // Arrange
            var emptyList = new List<Component>().AsMockDbSet();
            _compRepoMock.Setup(r => r.GetAll(It.IsAny<bool>())).Returns(emptyList);

            // Act
            var result = await _sut.GetComponentDetailsByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetFilteredComponentsAsync_ShouldFilterBySearchTerm()
        {
            // Arrange
            var category = new Category { Id = 1, Name = "CPU", Slug = "cpu" };
            var manufacturer = new Manufacturer { Id = 1, Name = "AMD", Slug = "amd" };

            var components = new List<Component>
            {
                new Component { Id = 1, ModelName = "AMD Ryzen 7 7800X3D", Category = category, Manufacturer = manufacturer, BasePrice = 399m, IsActive = true },
                new Component { Id = 2, ModelName = "Intel Core i7-14700K", Category = category, Manufacturer = manufacturer, BasePrice = 389m, IsActive = true }
            }.AsMockDbSet();

            _compRepoMock.Setup(r => r.GetAll(It.IsAny<bool>())).Returns(components);

            var filter = new ComponentFilterDto { Search = "Ryzen" };

            // Act
            var result = await _sut.GetFilteredComponentsAsync(filter);

            // Assert
            Assert.Single(result.Items);
            Assert.Equal("AMD Ryzen 7 7800X3D", result.Items[0].ModelName);
        }

        [Fact]
        public async Task CompareComponentsAsync_ShouldReturnParsedSpecsAndBenchmarkMetrics()
        {
            // Arrange
            var category = new Category { Id = 3, Name = "Graphics Card (GPU)", Slug = "gpu" };
            var mfgNvidia = new Manufacturer { Id = 1, Name = "NVIDIA", Slug = "nvidia" };
            var mfgAmd = new Manufacturer { Id = 2, Name = "AMD", Slug = "amd" };

            var categories = new List<Category> { category }.AsMockDbSet();
            _catRepoMock.Setup(r => r.GetAll(It.IsAny<bool>())).Returns(categories);

            var gpu1 = new Component
            {
                Id = 10,
                ModelName = "RTX 4080 Super",
                Category = category,
                Manufacturer = mfgNvidia,
                BasePrice = 999m,
                EstimatedWattage = 320,
                IsActive = true,
                SpecificationsJson = JsonSerializer.Serialize(new { VRAM = "16GB GDDR6X", CUDA_Cores = 10240, TimeSpyScore = 28500 })
            };

            var gpu2 = new Component
            {
                Id = 11,
                ModelName = "RX 7800 XT",
                Category = category,
                Manufacturer = mfgAmd,
                BasePrice = 489m,
                EstimatedWattage = 263,
                IsActive = true,
                SpecificationsJson = JsonSerializer.Serialize(new { VRAM = "16GB GDDR6", StreamProcessors = 3840, TimeSpyScore = 19800 })
            };

            var components = new List<Component> { gpu1, gpu2 }.AsMockDbSet();
            _compRepoMock.Setup(r => r.GetAll(It.IsAny<bool>())).Returns(components);

            // Act
            var result = await _sut.CompareComponentsAsync("gpu", new List<int> { 10, 11 });

            // Assert
            Assert.NotNull(result);
            Assert.Equal("gpu", result.CategorySlug);
            Assert.Equal(2, result.Components.Count);
            Assert.Equal(28500, result.Components[0].BenchmarkScore);
            Assert.Equal(19800, result.Components[1].BenchmarkScore);
            Assert.True(result.Components[0].Specs.ContainsKey("VRAM"));
        }
    }
}
