using AssembleX.Core.DTOs;

namespace AssembleX.Services.Interfaces
{
    public interface IManufacturerManager
    {
        Task<List<ManufacturerDto>> GetAllManufacturersAsync();
        Task<ManufacturerDto?> GetManufacturerByIdAsync(int id);
        Task<ManufacturerDto> CreateManufacturerAsync(ManufacturerCreateDto dto);
        Task UpdateManufacturerAsync(ManufacturerUpdateDto dto);
        Task DeleteManufacturerAsync(int id);
    }
}
