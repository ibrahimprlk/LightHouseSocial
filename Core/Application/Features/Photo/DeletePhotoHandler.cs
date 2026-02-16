using Application.Common;
using Domain.Interfaces;

namespace Application.Features.Photo
{
    public class DeletePhotoHandler(
     IPhotoRepository repository,
     IPhotoStorageService storage)
    {
        private readonly IPhotoRepository _repository = repository;
        private readonly IPhotoStorageService _storage = storage;

        public async Task<Result> HandleAsync(Guid photoId)
        {
            var photo = await _repository.GetByIdAsync(photoId);
            if (photo == null)
                return Result.Fail("Photo not found.");

            await _storage.DeleteAsync(photo.FileName);
            await _repository.DeleteAsync(photoId);

            return Result.Ok();
        }
    }
}
