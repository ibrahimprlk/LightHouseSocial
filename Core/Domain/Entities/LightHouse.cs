using Domain.Common;
using Domain.ValueObjects;

namespace Domain.Entities
{
    public class LightHouse:EntityBase
    {       
        protected LightHouse()
        {
            
        }

        public LightHouse(string? name, string? country, Coordinates location)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Country = country ?? throw new ArgumentNullException(nameof(country));
            Location = location;
        }

        public string? Name { get; private set; }
        public string? Country { get; private set; }
        public Coordinates Location { get; private set; }
        public List<Photo> Photos { get; } = [];
    }
}
