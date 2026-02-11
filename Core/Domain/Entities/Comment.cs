using Domain.Common;
using Domain.ValueObjects;

namespace Domain.Entities
{
    public class Comment:EntityBase
    {       

        protected Comment()
        {
            
        }

        public Comment(Guid userId, Guid photoId, string? text, Rating rating)
        {
            UserId = userId;
            PhotoId = photoId;
            Text = text;
            Rating = rating;
            CreatedDate = DateTime.UtcNow;
        }

        public Guid UserId { get; private set; }
        public Guid PhotoId { get; private set; }
        public string? Text { get; private set; }
        public Rating Rating { get; private set; }
        public DateTime CreatedDate { get; private set; }

    }
}
