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
    public class PcBuildManagerTests
    {
        private readonly Mock<IRepository<PcBuild, ApplicationDbContext>> _buildRepoMock = new();
        private readonly Mock<IRepository<Component, ApplicationDbContext>> _compRepoMock = new();
        private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
        private readonly Mock<ILogger<PcBuildManager>> _loggerMock = new();
        private readonly IMapper _mapper;
        private readonly PcBuildManager _sut;

        public PcBuildManagerTests()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
            _mapper = config.CreateMapper();

            _sut = new PcBuildManager(
                _buildRepoMock.Object,
                _compRepoMock.Object,
                _unitOfWorkMock.Object,
                _mapper,
                _loggerMock.Object);
        }

        [Fact]
        public async Task CalculateTotalWattageAsync_ShouldReturnSumOfSelectedComponents()
        {
            // Arrange
            var components = new List<Component>
            {
                new Component { Id = 1, ModelName = "AMD Ryzen 7 7800X3D", EstimatedWattage = 120, BasePrice = 399 },
                new Component { Id = 2, ModelName = "RTX 4080 Super", EstimatedWattage = 320, BasePrice = 999 },
                new Component { Id = 3, ModelName = "RAM DDR5", EstimatedWattage = 15, BasePrice = 119 }
            }.AsMockDbSet();

            _compRepoMock.Setup(r => r.GetAll(It.IsAny<bool>())).Returns(components);

            // Act
            var totalWattage = await _sut.CalculateTotalWattageAsync(new[] { 1, 2, 3 });

            // Assert
            Assert.Equal(455, totalWattage);
        }

        [Fact]
        public async Task CompareBuildsAsync_ShouldCalculateCorrectPriceAndWattageDifference()
        {
            // Arrange
            var build1 = new PcBuild
            {
                Id = 1,
                BuildName = "Rig 1",
                TotalPrice = 2000m,
                TotalWattage = 500,
                ShareCode = "BX-TEST1"
            };

            var build2 = new PcBuild
            {
                Id = 2,
                BuildName = "Rig 2",
                TotalPrice = 1500m,
                TotalWattage = 350,
                ShareCode = "BX-TEST2"
            };

            var builds = new List<PcBuild> { build1, build2 }.AsMockDbSet();

            _buildRepoMock.Setup(r => r.GetAll(It.IsAny<bool>())).Returns(builds);

            // Act
            var comparison = await _sut.CompareBuildsAsync(1, 2);

            // Assert
            Assert.NotNull(comparison);
            Assert.Equal(500m, comparison.PriceDifference);
            Assert.Equal(150, comparison.WattageDifference);
        }
    }
}
