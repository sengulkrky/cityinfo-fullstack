using System.Text.Json;
using CityInfo.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace CityInfo.API.DbContexts;

public static class CityInfoSeeder
{
    public static async Task SeedAsync(CityInfoContext context)
    {
        if (await context.Cities.AnyAsync())
        {
            return;
        }

        var path = Path.Combine(AppContext.BaseDirectory, "Data", "seed-data.json");
        var json = await File.ReadAllTextAsync(path);

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var cities = JsonSerializer.Deserialize<List<City>>(json, options)
            ?? throw new InvalidOperationException($"Could not read seed data from {path}.");

        context.Cities.AddRange(cities);
        await context.SaveChangesAsync();
    }
}
