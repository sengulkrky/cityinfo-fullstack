using CityInfo.API.Entities;
using CityInfo.API.Models;

namespace CityInfo.API.Services;

public interface ICityInfoRepository
{
    Task<(IEnumerable<City>, PaginationMetadata?)> GetCitiesReadOnlyAsync(string? name,
        string? searchQuery,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    Task<bool> CityExistsAsync(int cityId,
        CancellationToken cancellationToken);
    Task<City?> GetCityAsync(int cityId,
        bool includePointsOfInterest,
        CancellationToken cancellationToken);
    Task<IEnumerable<PointOfInterest>> GetPointsOfInterestForCityAsync(int cityId,
        CancellationToken cancellationToken);
    Task<PointOfInterest?> GetPointOfInterestForCityAsync(int cityId,
        int pointOfInterestId,
        CancellationToken cancellationToken);
    Task AddPointOfInterestForCityAsync(int cityId,
        PointOfInterest pointOfInterest,
        CancellationToken cancellationToken);
    void DeletePointOfInterest(PointOfInterest pointOfInterest);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
