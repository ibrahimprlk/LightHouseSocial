using Domain.Entities;

namespace Domain.Interfaces
{
    public interface ILightHouseRepository
    {
        Task AddAsync(LightHouse lightHouse);
        Task UpdateAsync(LightHouse lightHouse);
        Task DeleteAsync(Guid id);
        Task<LightHouse?> GetByIdAsync(Guid id);
        Task<IEnumerable<LightHouse>> GetAllAsync();
    }
}
