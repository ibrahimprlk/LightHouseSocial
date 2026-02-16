using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IPhotoRepository
    {
        Task AddAsync(Photo photo);
        Task<Photo?> GetByIdAsync(Guid id);
        Task DeleteAsync(Guid id);
        Task<IEnumerable<Photo>> GetByLightHouseIdAsync(Guid lightHouseId);
        Task<IEnumerable<Photo>> GetByUserIdAsync(Guid userId);
    }
}
