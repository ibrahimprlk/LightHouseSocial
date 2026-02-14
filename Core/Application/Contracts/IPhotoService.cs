using Application.Dtos;

namespace Application.Contracts
{
    public interface IPhotoService
    {
        Task<Guid> UploadAsync(PhotoDto dto, Stream fileContent);
        Task DeleteAsync(Guid photoId);
    }
}
