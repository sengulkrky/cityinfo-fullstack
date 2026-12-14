using CityInfo.API.Entities;
using CityInfo.API.Models;

namespace CityInfo.API.Services;

public interface ICityInfoRepository
{
    // ---------- Cities ----------

    Task<(IEnumerable<City>, PaginationMetadata?)> GetCitiesReadOnlyAsync(string? name,
        string? continent,
        string? country,
        string? searchQuery,
        string? orderBy,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    Task<City?> GetCityAsync(int cityId,
        bool includePointsOfInterest,
        CancellationToken cancellationToken);

    Task<bool> CityExistsAsync(int cityId,
        CancellationToken cancellationToken);

    Task<bool> CityNameExistsAsync(string cityName,
        int? excludeCityId,
        CancellationToken cancellationToken);

    void AddCity(City city);

    void DeleteCity(City city);

    // ---------- Points of interest ----------

    Task<IEnumerable<PointOfInterest>> GetPointsOfInterestForCityAsync(int cityId,
        CancellationToken cancellationToken);

    Task<PointOfInterest?> GetPointOfInterestForCityAsync(int cityId,
        int pointOfInterestId,
        CancellationToken cancellationToken);

    Task AddPointOfInterestForCityAsync(int cityId,
        PointOfInterest pointOfInterest,
        CancellationToken cancellationToken);

    void DeletePointOfInterest(PointOfInterest pointOfInterest);

    // ---------- Opslaan ----------

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
