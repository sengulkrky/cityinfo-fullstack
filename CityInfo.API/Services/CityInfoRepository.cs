using CityInfo.API.DbContexts;
using CityInfo.API.Entities;
using CityInfo.API.Models;
using Microsoft.EntityFrameworkCore;

namespace CityInfo.API.Services;

public class CityInfoRepository(CityInfoContext context) : ICityInfoRepository
{
    // ---------- Cities ----------

    public async Task<(IEnumerable<City>, PaginationMetadata?)> GetCitiesReadOnlyAsync(string? name,
        string? continent,
        string? country,
        string? searchQuery,
        string? orderBy,
        int pageNumber, 
        int pageSize,
        CancellationToken cancellationToken)
    {
        // collection to start from
        var collection = context.Cities as IQueryable<City>;
        
        // is er een name?
        if (!string.IsNullOrWhiteSpace(name))
        {
            name = name.Trim();
            collection = collection.Where(c => c.Name == name);
        }

        if (!string.IsNullOrWhiteSpace(continent))
        {
            continent = continent.Trim();
            collection = collection.Where(c => c.Continent == continent);
        }

        if (!string.IsNullOrWhiteSpace(country))
        {
            country = country.Trim();
            collection = collection.Where(c => c.Country == country);
        }

        // is er een searchQuery?
        if (!string.IsNullOrWhiteSpace(searchQuery))
        {
            searchQuery = searchQuery.Trim().ToLower();
            collection = collection.Where(c => c.Name.ToLower().Contains(searchQuery)
                || c.Country.ToLower().Contains(searchQuery)
                || c.Continent.ToLower().Contains(searchQuery)
                || (c.Description != null && c.Description.ToLower().Contains(searchQuery)));
        }

        var totalItemCount = await collection.CountAsync(cancellationToken);
        var paginationMetadata = new PaginationMetadata(totalItemCount, 
            pageSize, 
            pageNumber);

        collection = orderBy switch
        {
            "name_desc" => collection.OrderByDescending(c => c.Name),
            "country" => collection.OrderBy(c => c.Country),
            "country_desc" => collection.OrderByDescending(c => c.Country),
            "continent" => collection.OrderBy(c => c.Continent).ThenBy(c => c.Name),
            _ => collection.OrderBy(c => c.Name)
        };

        var collectionToReturn = await collection
            .AsNoTracking() // ik ga alleen lezen, objecten niet onthouden (sneller)
            .Skip(pageSize * (pageNumber - 1))
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (collectionToReturn, paginationMetadata);
    }

    // geen AsNoTracking: PUT en DELETE wijzigen deze entiteit
    public async Task<City?> GetCityAsync(int cityId, 
        bool includePointsOfInterest, 
        CancellationToken cancellationToken)
    {
        if (includePointsOfInterest)
        {
            return await context.Cities.Include(c => c.PointsOfInterest) // haal de POI's mee op
                .Where(c => c.Id == cityId).FirstOrDefaultAsync(cancellationToken);
        }

        return await context.Cities
            .Where(c => c.Id == cityId).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> CityExistsAsync(int cityId,
        CancellationToken cancellationToken)
    {
        return await context.Cities.AnyAsync(c => c.Id == cityId, // anyasync → bestaat er minstens één?
            cancellationToken);
    }

    // excludeCityId: bij PUT de eigen stad niet meetellen (null bij POST)
    public async Task<bool> CityNameExistsAsync(string cityName,
        int? excludeCityId,
        CancellationToken cancellationToken)
    {
        var normalizedName = cityName.Trim().ToLower();

        return await context.Cities
            .AnyAsync(c => c.Name.ToLower() == normalizedName
                && c.Id != excludeCityId,
                cancellationToken);
    }

    // geen async: Add/Remove doen geen database-call, alleen de change tracker
    public void AddCity(City city)
    {
        context.Cities.Add(city);
    }

    public void DeleteCity(City city)
    {
        context.Cities.Remove(city);
    }

    // ---------- Points of interest ----------

    public async Task<IEnumerable<PointOfInterest>> GetPointsOfInterestForCityAsync(int cityId,
        CancellationToken cancellationToken)
    {
        return await context.PointsOfInterest
            .Where(p => p.CityId == cityId).ToListAsync(cancellationToken);
    }

    public async Task<PointOfInterest?> GetPointOfInterestForCityAsync(int cityId, 
        int pointOfInterestId,
        CancellationToken cancellationToken)
    {
        return await context.PointsOfInterest
            .Where(p => p.CityId == cityId && p.Id == pointOfInterestId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddPointOfInterestForCityAsync(int cityId,
        PointOfInterest pointOfInterest,
        CancellationToken cancellationToken)
    {
        var city = await GetCityAsync(cityId, false, cancellationToken);
        city?.PointsOfInterest.Add(pointOfInterest);
    }

    public void DeletePointOfInterest(PointOfInterest pointOfInterest)
    {
        context.PointsOfInterest.Remove(pointOfInterest);
    }

    // ---------- Opslaan ----------

    // pas hier gaan alle wijzigingen naar de database
    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
    }
}
