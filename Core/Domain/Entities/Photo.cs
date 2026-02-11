using Domain.Common;
using Domain.ValueObjects;

namespace Domain.Entities
{
    public class Photo:EntityBase
    {
        protected Photo()
        {
            
        }
        public Photo(Guid userId, Guid lightHouseId, string? fileName, PhotoMetadata metadata)
        {
            UserId = userId;
            LightHouseId = lightHouseId;
            FileName = fileName;
            Metadata = metadata;
            UploadDate = DateTime.UtcNow;
        }

        public Guid UserId { get; private set; }
        public Guid LightHouseId { get; private set; }
        public string? FileName { get; private set; }
        public DateTime UploadDate { get; private set; }
        public PhotoMetadata Metadata { get; private set; }
        public List<Comment> Comments { get; } = [];
    }
}
