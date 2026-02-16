using Application.Common;
using Application.Dtos;
using Domain.Interfaces;

namespace Application.Features.LightHouse
{
    public class GetAllLightHousesHandler
    {
        private readonly ILightHouseRepository _repository;

        public GetAllLightHousesHandler(ILightHouseRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<IEnumerable<LightHouseDto>>> HandleAsync()
        {
            var lightHouses = await _repository.GetAllAsync();
            if (!lightHouses.Any())
            {
                return Result<IEnumerable<LightHouseDto>>.Fail("No Lightfouses found");
            }
            var dtos = lightHouses.Select(l => new LightHouseDto(
                l.Id,
                l.Name,
                l.CountryId,
                l.Location.Latitude,
                l.Location.Longtitude
                ));
            return Result<IEnumerable<LightHouseDto>>.Ok(dtos);
        }

    }
}
