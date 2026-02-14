using Domain.Common;
using Domain.Countries;
using Domain.ValueObjects;

namespace Domain.Entities
{
    public class LightHouse:EntityBase
    {       
        protected LightHouse()
        {
            
        }

        public LightHouse(string? name, Country country, Coordinates location)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Country = country ?? throw new ArgumentNullException(nameof(country));
            CountryId = country.Id;
            Location = location;
        }

        public string? Name { get; private set; }
        public int CountryId { get; private set; }
        public Country Country { get; private set; }
        public Coordinates Location { get; private set; }
        public List<Photo> Photos { get; } = [];
    }
}
