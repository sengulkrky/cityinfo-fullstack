using AutoMapper;
using CityInfo.API.Entities;
using CityInfo.API.Models;

namespace CityInfo.API.Services;

public class CityService(ICityInfoRepository repository, IMapper mapper) : ICityService
{
    public async Task<CityOperationResult> CreateCityAsync(CityForCreationDto cityForCreation, CancellationToken cancellationToken)
    {
        // 1. bestaat de naam al?
        if (await repository.CityNameExistsAsync(cityForCreation.Name, null, cancellationToken))
        {
            return CityOperationResult.NameAlreadyExists();
        }

        // 2. dto → entity
        var city = mapper.Map<City>(cityForCreation);
        city.Name = city.Name.Trim();

        // 3. toevoegen en opslaan
        repository.AddCity(city);
        await repository.SaveChangesAsync(cancellationToken);

        // 4. mappen (nu id ingevuld)
        return CityOperationResult.Successful(mapper.Map<CityWithoutPointsOfInterestDto>(city));
    }

    public async Task<CityOperationResult> UpdateCityAsync(int cityId, CityForUpdateDto cityForUpdate, CancellationToken cancellationToken)
    {
        // 1. bestaat de stad?
        var city = await repository.GetCityAsync(cityId, false, cancellationToken);

        if (city is null)
        {
            return CityOperationResult.NotFound();
        }

        // 2. heeft een andere stad deze naam al?
        if (await repository.CityNameExistsAsync(cityForUpdate.Name, cityId, cancellationToken))
        {
            return CityOperationResult.NameAlreadyExists();
        }

        // 3. dto over bestaande entity schrijven en opslaan
        mapper.Map(cityForUpdate, city);
        city.Name = city.Name.Trim();
        await repository.SaveChangesAsync(cancellationToken);

        return CityOperationResult.Successful();
    }

    public async Task<CityOperationResult> DeleteCityAsync(int cityId, CancellationToken cancellationToken)
    {
        // 1. bestaat de stad al?
        var city = await repository.GetCityAsync(cityId, false, cancellationToken);

        if (city is null)
        {
            return CityOperationResult.NotFound();
        }

        // 2. verwijderen (POI's gaan mee(cascade delete))
        repository.DeleteCity(city);
        await repository.SaveChangesAsync(cancellationToken);

        return CityOperationResult.Successful();
    }
}
