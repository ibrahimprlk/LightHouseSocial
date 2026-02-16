using Application.Common;
using Application.Dtos;
using Domain.Interfaces;
using Domain.ValueObjects;

namespace Application.Features.Photo
{
    public class UploadPhotoHandler
    {
        private readonly IPhotoStorageService _storageService;
        private readonly IPhotoRepository _photoRepository;

        public UploadPhotoHandler(IPhotoStorageService storageService, IPhotoRepository photoRepository)
        {
            _storageService = storageService;
            _photoRepository = photoRepository;
        }

        public async Task<Result<Guid>> HandleAsync(PhotoDto dto, Stream content)
        {
            if (content == null || content.Length==0)
            {
                return Result<Guid>.Fail("Photo Content is Empty");
            }

            var savedPath = await _storageService.SaveAsync(content,dto.FileName);
            var metadata = new PhotoMetadata(
                "N/A",
                "Unknown",
                dto.CameraModel,
                dto.UploadedAt
                );
            var photo = new Domain.Entities.Photo(dto.UserId,dto.LightHouseId,savedPath,metadata);
            await _photoRepository.AddAsync(photo);
            return Result<Guid>.Ok(photo.Id);
        }

    }
}
