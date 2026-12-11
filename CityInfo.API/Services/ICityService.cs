using CityInfo.API.Models;

namespace CityInfo.API.Services;

public interface ICityService
{
    Task<CityOperationResult> CreateCityAsync(CityForCreationDto cityForCreation, CancellationToken cancellationToken);

    Task<CityOperationResult> UpdateCityAsync(int cityId, CityForUpdateDto cityForUpdate, CancellationToken cancellationToken);

    Task<CityOperationResult> DeleteCityAsync(int cityId, CancellationToken cancellationToken);
}
