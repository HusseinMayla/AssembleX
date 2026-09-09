using AssembleX.Core.DTOs;

namespace AssembleX.Services.Interfaces
{
    public interface ICategoryManager
    {
        Task<List<CategoryDto>> GetAllCategoriesAsync();
        Task<CategoryDto?> GetCategoryBySlugAsync(string slug);
        Task<CategoryDto?> GetCategoryByIdAsync(int id);
        Task<CategoryDto> CreateCategoryAsync(CategoryCreateDto dto);
        Task UpdateCategoryAsync(CategoryUpdateDto dto);
        Task DeleteCategoryAsync(int id);
    }
}
