using System.Security.Cryptography;
using AutoMapper;
using AssembleX.Core.DTOs;
using AssembleX.Core.DTOs.Common;
using AssembleX.Core.Entities;
using AssembleX.Core.Enums;
using AssembleX.Core.Interfaces;
using AssembleX.Infrastructure.Data;
using AssembleX.Services.Exceptions;
using AssembleX.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AssembleX.Services.Managers
{
    public class PcBuildManager : IPcBuildManager
    {
        private readonly IRepository<PcBuild, ApplicationDbContext> _buildRepo;
        private readonly IRepository<Component, ApplicationDbContext> _componentRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<PcBuildManager> _logger;

        public PcBuildManager(
            IRepository<PcBuild, ApplicationDbContext> buildRepo,
            IRepository<Component, ApplicationDbContext> componentRepo,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<PcBuildManager> logger)
        {
            _buildRepo = buildRepo;
            _componentRepo = componentRepo;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PagedResult<PcBuildSummaryDto>> GetPublicBuildsAsync(int pageNumber = 1, int pageSize = 9, string? search = null)
        {
            var query = _buildRepo.GetAll(asNoTracking: true)
                .Include(b => b.BuildItems)
                .Where(b => b.IsPublic);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(b => b.BuildName.ToLower().Contains(term) || (b.Description != null && b.Description.ToLower().Contains(term)));
            }

            query = query.OrderByDescending(b => b.CreatedAtUtc);

            var totalCount = await query.CountAsync();
            pageNumber = pageNumber < 1 ? 1 : pageNumber;
            pageSize = pageSize < 1 ? 9 : pageSize;

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var dtos = _mapper.Map<List<PcBuildSummaryDto>>(items);

            return new PagedResult<PcBuildSummaryDto>
            {
                Items = dtos,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<List<PcBuildSummaryDto>> GetUserBuildsAsync(string userId)
        {
            var builds = await _buildRepo.GetAll(asNoTracking: true)
                .Include(b => b.BuildItems)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.UpdatedAtUtc)
                .ToListAsync();

            return _mapper.Map<List<PcBuildSummaryDto>>(builds);
        }

        public async Task<PcBuildDto?> GetBuildByIdAsync(int id)
        {
            var build = await _buildRepo.GetAll(asNoTracking: true)
                .Include(b => b.BuildItems)
                    .ThenInclude(bi => bi.Component)
                        .ThenInclude(c => c.Category)
                .Include(b => b.BuildItems)
                    .ThenInclude(bi => bi.Component)
                        .ThenInclude(c => c.Manufacturer)
                .FirstOrDefaultAsync(b => b.Id == id);

            return build == null ? null : _mapper.Map<PcBuildDto>(build);
        }

        public async Task<PcBuildDto?> GetBuildByShareCodeAsync(string shareCode)
        {
            var build = await _buildRepo.GetAll(asNoTracking: true)
                .Include(b => b.BuildItems)
                    .ThenInclude(bi => bi.Component)
                        .ThenInclude(c => c.Category)
                .Include(b => b.BuildItems)
                    .ThenInclude(bi => bi.Component)
                        .ThenInclude(c => c.Manufacturer)
                .FirstOrDefaultAsync(b => b.ShareCode.ToUpper() == shareCode.ToUpper());

            return build == null ? null : _mapper.Map<PcBuildDto>(build);
        }

        public async Task<PcBuildDto> CreateBuildAsync(PcBuildCreateDto dto, string? userId, string? userDisplayName)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var build = new PcBuild
                {
                    UserId = userId,
                    UserDisplayName = userDisplayName ?? "AssembleX Builder",
                    BuildName = dto.BuildName,
                    Description = dto.Description,
                    IsPublic = dto.IsPublic,
                    ShareCode = GenerateShareCode(),
                    CreatedAtUtc = DateTime.UtcNow,
                    UpdatedAtUtc = DateTime.UtcNow
                };

                decimal totalPrice = 0;
                int totalWattage = 0;

                if (dto.Items != null && dto.Items.Any())
                {
                    var compIds = dto.Items.Select(i => i.ComponentId).Distinct().ToList();
                    var components = await _componentRepo.GetAll(asNoTracking: true)
                        .Where(c => compIds.Contains(c.Id))
                        .ToDictionaryAsync(c => c.Id, c => c);

                    foreach (var itemDto in dto.Items)
                    {
                        if (components.TryGetValue(itemDto.ComponentId, out var component))
                        {
                            var unitPrice = component.BasePrice;
                            var buildItem = new BuildItem
                            {
                                PcBuild = build,
                                ComponentId = component.Id,
                                SlotType = itemDto.SlotType,
                                Quantity = itemDto.Quantity > 0 ? itemDto.Quantity : 1,
                                UnitPriceAtAddition = unitPrice
                            };

                            build.BuildItems.Add(buildItem);
                            totalPrice += unitPrice * buildItem.Quantity;
                            totalWattage += component.EstimatedWattage * buildItem.Quantity;
                        }
                    }
                }

                build.TotalPrice = totalPrice;
                build.TotalWattage = totalWattage;
                build.EstimatedPerformanceTier = DeterminePerformanceTier(totalPrice);

                await _buildRepo.InsertAsync(build);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("PC Build '{BuildName}' created with ShareCode {ShareCode}", build.BuildName, build.ShareCode);
                return await GetBuildByIdAsync(build.Id) ?? _mapper.Map<PcBuildDto>(build);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Failed to create PC Build '{BuildName}'", dto.BuildName);
                throw;
            }
        }

        public async Task UpdateBuildAsync(PcBuildUpdateDto dto, string? userId)
        {
            var build = await _buildRepo.GetAll()
                .Include(b => b.BuildItems)
                .FirstOrDefaultAsync(b => b.Id == dto.Id);

            if (build == null)
            {
                throw new EntityNotFoundException(nameof(PcBuild), dto.Id);
            }

            if (userId != null && build.UserId != null && build.UserId != userId)
            {
                throw new BusinessRuleValidationException("You do not have permission to modify this build.");
            }

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                build.BuildName = dto.BuildName;
                build.Description = dto.Description;
                build.IsPublic = dto.IsPublic;
                build.UpdatedAtUtc = DateTime.UtcNow;

                // Clear existing items and re-populate
                build.BuildItems.Clear();

                decimal totalPrice = 0;
                int totalWattage = 0;

                if (dto.Items != null && dto.Items.Any())
                {
                    var compIds = dto.Items.Select(i => i.ComponentId).Distinct().ToList();
                    var components = await _componentRepo.GetAll(asNoTracking: true)
                        .Where(c => compIds.Contains(c.Id))
                        .ToDictionaryAsync(c => c.Id, c => c);

                    foreach (var itemDto in dto.Items)
                    {
                        if (components.TryGetValue(itemDto.ComponentId, out var component))
                        {
                            var unitPrice = component.BasePrice;
                            var buildItem = new BuildItem
                            {
                                PcBuildId = build.Id,
                                ComponentId = component.Id,
                                SlotType = itemDto.SlotType,
                                Quantity = itemDto.Quantity > 0 ? itemDto.Quantity : 1,
                                UnitPriceAtAddition = unitPrice
                            };

                            build.BuildItems.Add(buildItem);
                            totalPrice += unitPrice * buildItem.Quantity;
                            totalWattage += component.EstimatedWattage * buildItem.Quantity;
                        }
                    }
                }

                build.TotalPrice = totalPrice;
                build.TotalWattage = totalWattage;
                build.EstimatedPerformanceTier = DeterminePerformanceTier(totalPrice);

                await _buildRepo.UpdateAsync(build);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("PC Build ID {Id} updated successfully", build.Id);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Failed to update PC Build ID {Id}", dto.Id);
                throw;
            }
        }

        public async Task DeleteBuildAsync(int id, string? userId, bool isAdmin = false)
        {
            var build = await _buildRepo.GetByIdAsync(id);
            if (build == null)
            {
                throw new EntityNotFoundException(nameof(PcBuild), id);
            }

            if (!isAdmin && userId != null && build.UserId != null && build.UserId != userId)
            {
                throw new BusinessRuleValidationException("You do not have permission to delete this build.");
            }

            await _buildRepo.DeleteAsync(build);
            await _unitOfWork.SaveChangesAsync();
            _logger.LogInformation("PC Build ID {Id} deleted", id);
        }

        public async Task<PcBuildDto> DuplicateBuildAsync(int buildId, string? newUserId, string? newDisplayName)
        {
            var original = await GetBuildByIdAsync(buildId);
            if (original == null)
            {
                throw new EntityNotFoundException(nameof(PcBuild), buildId);
            }

            var createDto = new PcBuildCreateDto
            {
                BuildName = $"{original.BuildName} (Copy)",
                Description = original.Description,
                IsPublic = false,
                Items = original.Items.Select(i => new BuildItemAddDto
                {
                    ComponentId = i.ComponentId,
                    SlotType = i.SlotType,
                    Quantity = i.Quantity
                }).ToList()
            };

            return await CreateBuildAsync(createDto, newUserId, newDisplayName);
        }

        public async Task<BuildComparisonDto> CompareBuildsAsync(int build1Id, int build2Id)
        {
            var b1 = await GetBuildByIdAsync(build1Id);
            if (b1 == null) throw new EntityNotFoundException(nameof(PcBuild), build1Id);

            var b2 = await GetBuildByIdAsync(build2Id);
            if (b2 == null) throw new EntityNotFoundException(nameof(PcBuild), build2Id);

            return new BuildComparisonDto
            {
                Build1 = b1,
                Build2 = b2
            };
        }

        public async Task<int> CalculateTotalWattageAsync(IEnumerable<int> componentIds)
        {
            if (componentIds == null || !componentIds.Any())
                return 0;

            var idList = componentIds.Distinct().ToList();
            var total = await _componentRepo.GetAll(asNoTracking: true)
                .Where(c => idList.Contains(c.Id))
                .SumAsync(c => c.EstimatedWattage);

            return total;
        }

        private static string GenerateShareCode()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var bytes = new byte[6];
            RandomNumberGenerator.Fill(bytes);
            var code = new char[6];
            for (int i = 0; i < 6; i++)
            {
                code[i] = chars[bytes[i] % chars.Length];
            }
            return $"BX-{new string(code)}";
        }

        private static PerformanceTier DeterminePerformanceTier(decimal totalPrice)
        {
            if (totalPrice < 600m) return PerformanceTier.Budget;
            if (totalPrice < 1200m) return PerformanceTier.MidRange;
            if (totalPrice < 2200m) return PerformanceTier.HighEnd;
            return PerformanceTier.Enthusiast;
        }
    }
}
