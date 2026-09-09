using System.Text.Json;
using AutoMapper;
using AssembleX.Core.DTOs;
using AssembleX.Core.DTOs.Common;
using AssembleX.Core.Entities;
using AssembleX.Core.Interfaces;
using AssembleX.Infrastructure.Data;
using AssembleX.Services.Exceptions;
using AssembleX.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AssembleX.Services.Managers
{
    public class ComponentManager : IComponentManager
    {
        private readonly IRepository<Component, ApplicationDbContext> _componentRepo;
        private readonly IRepository<Category, ApplicationDbContext> _categoryRepo;
        private readonly IRepository<Manufacturer, ApplicationDbContext> _manufacturerRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<ComponentManager> _logger;

        public ComponentManager(
            IRepository<Component, ApplicationDbContext> componentRepo,
            IRepository<Category, ApplicationDbContext> categoryRepo,
            IRepository<Manufacturer, ApplicationDbContext> manufacturerRepo,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<ComponentManager> logger)
        {
            _componentRepo = componentRepo;
            _categoryRepo = categoryRepo;
            _manufacturerRepo = manufacturerRepo;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PagedResult<ComponentSummaryDto>> GetFilteredComponentsAsync(ComponentFilterDto filter)
        {
            var query = _componentRepo.GetAll(asNoTracking: true)
                .Include(c => c.Category)
                .Include(c => c.Manufacturer)
                .Include(c => c.RetailerListings)
                .Include(c => c.Reviews)
                .Where(c => c.IsActive);

            // Filter by search term
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var term = filter.Search.Trim().ToLower();
                query = query.Where(c =>
                    c.ModelName.ToLower().Contains(term) ||
                    (c.PartNumber != null && c.PartNumber.ToLower().Contains(term)) ||
                    c.Manufacturer.Name.ToLower().Contains(term) ||
                    c.Category.Name.ToLower().Contains(term));
            }

            // Filter by Category
            if (filter.CategoryId.HasValue)
            {
                query = query.Where(c => c.CategoryId == filter.CategoryId.Value);
            }
            else if (!string.IsNullOrWhiteSpace(filter.CategorySlug))
            {
                query = query.Where(c => c.Category.Slug == filter.CategorySlug);
            }

            // Filter by Manufacturer
            if (filter.ManufacturerId.HasValue)
            {
                query = query.Where(c => c.ManufacturerId == filter.ManufacturerId.Value);
            }

            // Filter by Price range
            if (filter.MinPrice.HasValue)
            {
                query = query.Where(c => c.BasePrice >= filter.MinPrice.Value);
            }
            if (filter.MaxPrice.HasValue)
            {
                query = query.Where(c => c.BasePrice <= filter.MaxPrice.Value);
            }

            // Filter by Socket / FormFactor
            if (!string.IsNullOrWhiteSpace(filter.Socket))
            {
                query = query.Where(c => c.Socket == filter.Socket);
            }
            if (!string.IsNullOrWhiteSpace(filter.FormFactor))
            {
                query = query.Where(c => c.FormFactor == filter.FormFactor);
            }

            // Sorting
            query = filter.SortBy?.ToLower() switch
            {
                "price_asc" => query.OrderBy(c => c.BasePrice),
                "price_desc" => query.OrderByDescending(c => c.BasePrice),
                "name_asc" => query.OrderBy(c => c.ModelName),
                "name_desc" => query.OrderByDescending(c => c.ModelName),
                "wattage_asc" => query.OrderBy(c => c.EstimatedWattage),
                "wattage_desc" => query.OrderByDescending(c => c.EstimatedWattage),
                _ => query.OrderByDescending(c => c.CreatedAtUtc)
            };

            var totalCount = await query.CountAsync();
            var pageNumber = filter.PageNumber < 1 ? 1 : filter.PageNumber;
            var pageSize = filter.PageSize < 1 ? 12 : filter.PageSize;

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var dtos = _mapper.Map<List<ComponentSummaryDto>>(items);

            return new PagedResult<ComponentSummaryDto>
            {
                Items = dtos,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<ComponentDetailsDto?> GetComponentDetailsByIdAsync(int id)
        {
            var component = await _componentRepo.GetAll(asNoTracking: true)
                .Include(c => c.Category)
                .Include(c => c.Manufacturer)
                .Include(c => c.RetailerListings)
                .Include(c => c.Reviews)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (component == null)
            {
                return null;
            }

            var dto = _mapper.Map<ComponentDetailsDto>(component);
            dto.ParsedSpecifications = ParseSpecifications(component.SpecificationsJson);
            return dto;
        }

        public async Task<ComponentDto?> GetComponentByIdAsync(int id)
        {
            var component = await _componentRepo.GetAll(asNoTracking: true)
                .Include(c => c.Category)
                .Include(c => c.Manufacturer)
                .Include(c => c.RetailerListings)
                .Include(c => c.Reviews)
                .FirstOrDefaultAsync(c => c.Id == id);

            return component == null ? null : _mapper.Map<ComponentDto>(component);
        }

        public async Task<List<ComponentSummaryDto>> GetFeaturedComponentsAsync(int count = 6)
        {
            var components = await _componentRepo.GetAll(asNoTracking: true)
                .Include(c => c.Category)
                .Include(c => c.Manufacturer)
                .Include(c => c.RetailerListings)
                .Include(c => c.Reviews)
                .Where(c => c.IsActive)
                .OrderByDescending(c => c.BasePrice)
                .Take(count)
                .ToListAsync();

            return _mapper.Map<List<ComponentSummaryDto>>(components);
        }

        public async Task<List<ComponentSummaryDto>> GetComponentsByCategorySlugAsync(string categorySlug)
        {
            var components = await _componentRepo.GetAll(asNoTracking: true)
                .Include(c => c.Category)
                .Include(c => c.Manufacturer)
                .Include(c => c.RetailerListings)
                .Include(c => c.Reviews)
                .Where(c => c.IsActive && c.Category.Slug == categorySlug)
                .OrderBy(c => c.ModelName)
                .ToListAsync();

            return _mapper.Map<List<ComponentSummaryDto>>(components);
        }

        public async Task<List<ComponentSummaryDto>> GetComponentsByIdsAsync(IEnumerable<int> ids)
        {
            var idList = ids.Distinct().ToList();
            if (!idList.Any()) return new List<ComponentSummaryDto>();

            var components = await _componentRepo.GetAll(asNoTracking: true)
                .Include(c => c.Category)
                .Include(c => c.Manufacturer)
                .Include(c => c.RetailerListings)
                .Include(c => c.Reviews)
                .Where(c => c.IsActive && idList.Contains(c.Id))
                .ToListAsync();

            return _mapper.Map<List<ComponentSummaryDto>>(components);
        }

        public async Task<ComponentComparisonDto> CompareComponentsAsync(string categorySlug, List<int> componentIds)
        {
            var category = await _categoryRepo.GetAll(asNoTracking: true)
                .FirstOrDefaultAsync(c => c.Slug == categorySlug) 
                ?? await _categoryRepo.GetAll(asNoTracking: true).OrderBy(c => c.DisplayOrder).FirstOrDefaultAsync();

            var actualSlug = category?.Slug ?? "gpu";
            var categoryName = category?.Name ?? "Graphics Cards";

            var distinctIds = componentIds.Distinct().Take(4).ToList();

            List<Component> components;
            if (distinctIds.Any())
            {
                components = await _componentRepo.GetAll(asNoTracking: true)
                    .Include(c => c.Category)
                    .Include(c => c.Manufacturer)
                    .Include(c => c.RetailerListings)
                    .Include(c => c.Reviews)
                    .Where(c => c.IsActive && distinctIds.Contains(c.Id))
                    .ToListAsync();

                if (components.Any())
                {
                    actualSlug = components.First().Category.Slug;
                    categoryName = components.First().Category.Name;
                }
            }
            else
            {
                var query = _componentRepo.GetAll(asNoTracking: true)
                    .Include(c => c.Category)
                    .Include(c => c.Manufacturer)
                    .Include(c => c.RetailerListings)
                    .Include(c => c.Reviews)
                    .Where(c => c.IsActive && c.Category.Slug == actualSlug);

                // Default to top 3 components in this category if none specified
                components = await query.OrderByDescending(c => c.BasePrice).Take(3).ToListAsync();
            }

            var items = new List<ComponentComparisonItemDto>();
            var allSpecKeys = new HashSet<string>();

            foreach (var c in components)
            {
                var specs = ParseSpecifications(c.SpecificationsJson);
                foreach (var k in specs.Keys)
                {
                    allSpecKeys.Add(k);
                }

                var (benchmarkScore, benchmarkLabel) = CalculateBenchmarkScore(actualSlug, specs, c.BasePrice, c.EstimatedWattage);
                var effectivePrice = c.RetailerListings.Any(r => r.IsInStock) 
                    ? c.RetailerListings.Where(r => r.IsInStock).Min(r => r.CurrentPrice) 
                    : c.BasePrice;

                var perfPerDollar = effectivePrice > 0 ? Math.Round((decimal)benchmarkScore / effectivePrice, 2) : 0;

                items.Add(new ComponentComparisonItemDto
                {
                    Id = c.Id,
                    ModelName = c.ModelName,
                    PartNumber = c.PartNumber,
                    ManufacturerName = c.Manufacturer.Name,
                    BasePrice = c.BasePrice,
                    BestRetailerPrice = effectivePrice,
                    EstimatedWattage = c.EstimatedWattage,
                    Socket = c.Socket,
                    FormFactor = c.FormFactor,
                    ImageUrl = c.ImageUrl,
                    AverageRating = c.Reviews.Any() ? Math.Round(c.Reviews.Average(r => r.Rating), 1) : 0,
                    ReviewCount = c.Reviews.Count,
                    Specs = specs,
                    BenchmarkScore = benchmarkScore,
                    BenchmarkLabel = benchmarkLabel,
                    PerformancePerDollar = perfPerDollar,
                    RetailerListings = _mapper.Map<List<RetailerListingDto>>(c.RetailerListings.OrderBy(r => r.CurrentPrice))
                });
            }

            return new ComponentComparisonDto
            {
                CategorySlug = actualSlug,
                CategoryName = categoryName,
                Components = items,
                SpecKeys = allSpecKeys.ToList()
            };
        }

        public async Task<ComponentDto> CreateComponentAsync(ComponentCreateDto dto)
        {
            var category = await _categoryRepo.GetByIdAsync(dto.CategoryId);
            if (category == null)
            {
                throw new EntityNotFoundException(nameof(Category), dto.CategoryId);
            }

            var manufacturer = await _manufacturerRepo.GetByIdAsync(dto.ManufacturerId);
            if (manufacturer == null)
            {
                throw new EntityNotFoundException(nameof(Manufacturer), dto.ManufacturerId);
            }

            var entity = _mapper.Map<Component>(dto);
            await _componentRepo.InsertAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Component '{ModelName}' created with ID {Id}.", entity.ModelName, entity.Id);
            return _mapper.Map<ComponentDto>(entity);
        }

        public async Task UpdateComponentAsync(ComponentUpdateDto dto)
        {
            var existing = await _componentRepo.GetByIdAsync(dto.Id);
            if (existing == null)
            {
                throw new EntityNotFoundException(nameof(Component), dto.Id);
            }

            var category = await _categoryRepo.GetByIdAsync(dto.CategoryId);
            if (category == null)
            {
                throw new EntityNotFoundException(nameof(Category), dto.CategoryId);
            }

            var manufacturer = await _manufacturerRepo.GetByIdAsync(dto.ManufacturerId);
            if (manufacturer == null)
            {
                throw new EntityNotFoundException(nameof(Manufacturer), dto.ManufacturerId);
            }

            _mapper.Map(dto, existing);
            await _componentRepo.UpdateAsync(existing);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Component ID {Id} updated successfully.", dto.Id);
        }

        public async Task DeleteComponentAsync(int id)
        {
            var existing = await _componentRepo.GetByIdAsync(id);
            if (existing == null)
            {
                throw new EntityNotFoundException(nameof(Component), id);
            }

            await _componentRepo.DeleteAsync(existing);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Component ID {Id} deleted successfully.", id);
        }

        private static Dictionary<string, string> ParseSpecifications(string? json)
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(json)) return result;

            try
            {
                using var doc = JsonDocument.Parse(json);
                foreach (var prop in doc.RootElement.EnumerateObject())
                {
                    result[FormatSpecKey(prop.Name)] = prop.Value.ToString();
                }
            }
            catch
            {
                // Fallback if raw text
            }

            return result;
        }

        private static string FormatSpecKey(string key)
        {
            return key switch
            {
                "P_Cores" => "Performance Cores",
                "E_Cores" => "Efficiency Cores",
                "CUDA_Cores" => "CUDA Cores",
                "SequentialRead" => "Sequential Read",
                "SequentialWrite" => "Sequential Write",
                "MaxMemory" => "Max Memory Capacity",
                "MemorySlots" => "RAM Slots",
                "BaseClock" => "Base Clock",
                "BoostClock" => "Boost Clock",
                "L3Cache" => "L3 Cache",
                "SmartCache" => "Smart Cache",
                "MemoryBus" => "Memory Bus Width",
                "RadiatorSize" => "Radiator Size",
                "PumpSpeed" => "Pump Speed",
                "NoiseLevel" => "Noise Level",
                "PreInstalledFans" => "Included Fans",
                "RadiatorSupport" => "Radiator Support",
                "PowerDesign" => "VRM Power Phases",
                "PassMarkScore" => "PassMark Benchmark",
                "TimeSpyScore" => "3DMark TimeSpy Score",
                "ReadSpeedMBps" => "Seq. Read Speed (MB/s)",
                "WriteSpeedMBps" => "Seq. Write Speed (MB/s)",
                "LatencyNs" => "First Word Latency (ns)",
                _ => key
            };
        }

        private static (int Score, string Label) CalculateBenchmarkScore(string slug, Dictionary<string, string> specs, decimal price, int wattage)
        {
            return slug switch
            {
                "gpu" => CalculateGpuBenchmark(specs, price),
                "cpu" => CalculateCpuBenchmark(specs, price),
                "ram" => CalculateRamBenchmark(specs),
                "storage" => CalculateStorageBenchmark(specs),
                "power-supply" => (wattage > 0 ? wattage : (int)price * 7, "Output Capacity (W)"),
                _ => ((int)price, "Value Index")
            };
        }

        private static (int Score, string Label) CalculateGpuBenchmark(Dictionary<string, string> specs, decimal price)
        {
            if ((specs.TryGetValue("3DMark TimeSpy Score", out var ts) || specs.TryGetValue("TimeSpyScore", out ts)) && int.TryParse(ts, out var score))
            {
                return (score, "3DMark TimeSpy (Graphics Index)");
            }
            if ((specs.TryGetValue("CUDA Cores", out var cudaStr) || specs.TryGetValue("CUDA_Cores", out cudaStr)) && int.TryParse(cudaStr, out var cuda))
            {
                return (cuda * 2, "3DMark TimeSpy (Est.)");
            }
            if ((specs.TryGetValue("Stream Processors", out var spStr) || specs.TryGetValue("StreamProcessors", out spStr)) && int.TryParse(spStr, out var sp))
            {
                return (sp * 5, "3DMark TimeSpy (Est.)");
            }

            // Estimate based on price
            var est = (int)(price * 26);
            return (est, "3DMark TimeSpy (Est.)");
        }

        private static (int Score, string Label) CalculateCpuBenchmark(Dictionary<string, string> specs, decimal price)
        {
            if ((specs.TryGetValue("PassMark Benchmark", out var pm) || specs.TryGetValue("PassMarkScore", out pm)) && int.TryParse(pm, out var score))
            {
                return (score, "PassMark Multi-Thread Score");
            }
            if (specs.TryGetValue("Threads", out var thStr) && int.TryParse(thStr, out var th))
            {
                return (th * 2200, "PassMark CPU Mark (Est.)");
            }

            var est = (int)(price * 110);
            return (est, "PassMark CPU Mark (Est.)");
        }

        private static (int Score, string Label) CalculateRamBenchmark(Dictionary<string, string> specs)
        {
            if (specs.TryGetValue("Speed", out var speedStr))
            {
                var digits = new string(speedStr.Where(char.IsDigit).ToArray());
                if (int.TryParse(digits, out var speed))
                {
                    return (speed, "Frequency Rating (MHz/MTs)");
                }
            }
            return (6000, "Frequency Rating (MHz)");
        }

        private static (int Score, string Label) CalculateStorageBenchmark(Dictionary<string, string> specs)
        {
            if (specs.TryGetValue("Sequential Read", out var readStr))
            {
                var digits = new string(readStr.Where(char.IsDigit).ToArray());
                if (int.TryParse(digits, out var speed))
                {
                    return (speed, "Sequential Read Speed (MB/s)");
                }
            }
            return (7000, "Sequential Read Speed (MB/s)");
        }
    }
}
