using Application.Common;
using Application.Dtos;
using Domain.Countries;
using Domain.Interfaces;
using Domain.ValueObjects;

namespace Application.Features.LightHouse
{
    public class CreateLightHouseHandler
    {
        private readonly ILightHouseRepository _repository;
        private readonly ICountryRegister _countryRegister;

        public CreateLightHouseHandler(ILightHouseRepository repository, ICountryRegister countryRegister)
        {
            _repository = repository;
            _countryRegister = countryRegister;
        }

        public async Task<Result<Guid>> HandleAsync(LightHouseDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return Result<Guid>.Fail("LightHouse name is required");
            }
            Country? country;
            try
            {
                country = _countryRegister.GetById(dto.CountryId);
            }
            catch (Exception ex)
            {
                return Result<Guid>.Fail($"Invalid country Id : {dto.CountryId}, {ex.Message}");
            }
            var location = new Coordinates(dto.Latitude,dto.Longitude);
            var lightHouse = new Domain.Entities.LightHouse(dto.Name,country,location);
            await _repository.AddAsync(lightHouse);

            return Result<Guid>.Ok(lightHouse.Id);
        }
    }
}
