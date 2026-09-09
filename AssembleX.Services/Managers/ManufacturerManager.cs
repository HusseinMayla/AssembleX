using AutoMapper;
using AssembleX.Core.DTOs;
using AssembleX.Core.Entities;
using AssembleX.Core.Interfaces;
using AssembleX.Infrastructure.Data;
using AssembleX.Services.Exceptions;
using AssembleX.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AssembleX.Services.Managers
{
    public class ManufacturerManager : IManufacturerManager
    {
        private readonly IRepository<Manufacturer, ApplicationDbContext> _manufacturerRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<ManufacturerManager> _logger;

        public ManufacturerManager(
            IRepository<Manufacturer, ApplicationDbContext> manufacturerRepo,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<ManufacturerManager> logger)
        {
            _manufacturerRepo = manufacturerRepo;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<ManufacturerDto>> GetAllManufacturersAsync()
        {
            var manufacturers = await _manufacturerRepo.GetAll(asNoTracking: true)
                .Include(m => m.Components)
                .OrderBy(m => m.Name)
                .ToListAsync();

            return _mapper.Map<List<ManufacturerDto>>(manufacturers);
        }

        public async Task<ManufacturerDto?> GetManufacturerByIdAsync(int id)
        {
            var manufacturer = await _manufacturerRepo.GetAll(asNoTracking: true)
                .Include(m => m.Components)
                .FirstOrDefaultAsync(m => m.Id == id);

            return manufacturer == null ? null : _mapper.Map<ManufacturerDto>(manufacturer);
        }

        public async Task<ManufacturerDto> CreateManufacturerAsync(ManufacturerCreateDto dto)
        {
            var exists = await _manufacturerRepo.GetAll(asNoTracking: true).AnyAsync(m => m.Slug == dto.Slug);
            if (exists)
            {
                throw new BusinessRuleValidationException($"Manufacturer with slug '{dto.Slug}' already exists.");
            }

            var entity = _mapper.Map<Manufacturer>(dto);
            await _manufacturerRepo.InsertAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Manufacturer '{Name}' created.", entity.Name);
            return _mapper.Map<ManufacturerDto>(entity);
        }

        public async Task UpdateManufacturerAsync(ManufacturerUpdateDto dto)
        {
            var manufacturer = await _manufacturerRepo.GetByIdAsync(dto.Id);
            if (manufacturer == null)
            {
                throw new EntityNotFoundException(nameof(Manufacturer), dto.Id);
            }

            var slugConflict = await _manufacturerRepo.GetAll(asNoTracking: true)
                .AnyAsync(m => m.Slug == dto.Slug && m.Id != dto.Id);
            if (slugConflict)
            {
                throw new BusinessRuleValidationException($"Another manufacturer with slug '{dto.Slug}' already exists.");
            }

            _mapper.Map(dto, manufacturer);
            await _manufacturerRepo.UpdateAsync(manufacturer);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Manufacturer ID {Id} updated.", dto.Id);
        }

        public async Task DeleteManufacturerAsync(int id)
        {
            var manufacturer = await _manufacturerRepo.GetAll().Include(m => m.Components).FirstOrDefaultAsync(m => m.Id == id);
            if (manufacturer == null)
            {
                throw new EntityNotFoundException(nameof(Manufacturer), id);
            }

            if (manufacturer.Components.Any())
            {
                throw new BusinessRuleValidationException("Cannot delete manufacturer because it has associated components.");
            }

            await _manufacturerRepo.DeleteAsync(manufacturer);
            await _unitOfWork.SaveChangesAsync();
            _logger.LogInformation("Manufacturer ID {Id} deleted.", id);
        }
    }
}
