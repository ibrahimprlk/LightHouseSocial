using Application.Dtos;

namespace Application.Contracts
{
    public interface ILightHouseService
    {
        Task<IEnumerable<LightHouseDto>> GetAllAsync();
        Task<LightHouseDto?> GetByIdAsync(Guid id);
        Task<Guid> CreateAsync(LightHouseDto dto);
        Task<Guid> UpdateAsync(Guid id, LightHouseDto dto);
        Task DeleteAsync(Guid id);
    }
}
