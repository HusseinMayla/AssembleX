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
    public class CategoryManager : ICategoryManager
    {
        private readonly IRepository<Category, ApplicationDbContext> _categoryRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CategoryManager> _logger;

        public CategoryManager(
            IRepository<Category, ApplicationDbContext> categoryRepo,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CategoryManager> logger)
        {
            _categoryRepo = categoryRepo;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<CategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _categoryRepo.GetAll(asNoTracking: true)
                .Include(c => c.Components)
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.Name)
                .ToListAsync();

            return _mapper.Map<List<CategoryDto>>(categories);
        }

        public async Task<CategoryDto?> GetCategoryBySlugAsync(string slug)
        {
            var category = await _categoryRepo.GetAll(asNoTracking: true)
                .Include(c => c.Components)
                .FirstOrDefaultAsync(c => c.Slug == slug);

            return category == null ? null : _mapper.Map<CategoryDto>(category);
        }

        public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
        {
            var category = await _categoryRepo.GetAll(asNoTracking: true)
                .Include(c => c.Components)
                .FirstOrDefaultAsync(c => c.Id == id);

            return category == null ? null : _mapper.Map<CategoryDto>(category);
        }

        public async Task<CategoryDto> CreateCategoryAsync(CategoryCreateDto dto)
        {
            var exists = await _categoryRepo.GetAll(asNoTracking: true).AnyAsync(c => c.Slug == dto.Slug);
            if (exists)
            {
                throw new BusinessRuleValidationException($"Category with slug '{dto.Slug}' already exists.");
            }

            var entity = _mapper.Map<Category>(dto);
            await _categoryRepo.InsertAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Category '{Name}' created.", entity.Name);
            return _mapper.Map<CategoryDto>(entity);
        }

        public async Task UpdateCategoryAsync(CategoryUpdateDto dto)
        {
            var category = await _categoryRepo.GetByIdAsync(dto.Id);
            if (category == null)
            {
                throw new EntityNotFoundException(nameof(Category), dto.Id);
            }

            var slugConflict = await _categoryRepo.GetAll(asNoTracking: true)
                .AnyAsync(c => c.Slug == dto.Slug && c.Id != dto.Id);
            if (slugConflict)
            {
                throw new BusinessRuleValidationException($"Another category with slug '{dto.Slug}' already exists.");
            }

            _mapper.Map(dto, category);
            await _categoryRepo.UpdateAsync(category);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Category ID {Id} updated.", dto.Id);
        }

        public async Task DeleteCategoryAsync(int id)
        {
            var category = await _categoryRepo.GetAll().Include(c => c.Components).FirstOrDefaultAsync(c => c.Id == id);
            if (category == null)
            {
                throw new EntityNotFoundException(nameof(Category), id);
            }

            if (category.Components.Any())
            {
                throw new BusinessRuleValidationException("Cannot delete category because it contains active components.");
            }

            await _categoryRepo.DeleteAsync(category);
            await _unitOfWork.SaveChangesAsync();
            _logger.LogInformation("Category ID {Id} deleted.", id);
        }
    }
}
