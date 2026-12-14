using AutoMapper;
using CityInfo.API.Models;
using CityInfo.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace CityInfo.API.Controllers;

[ApiController]
[Route("api/cities")]
[Authorize]
public class CitiesController(ICityInfoRepository cityInfoRepository,
    ICityService cityService,
    IMapper mapper) : ControllerBase
{
    const int _maxCitiesPageSize = 20;

    [HttpGet()]
    public async Task<ActionResult<IEnumerable<CityWithoutPointsOfInterestDto>>> GetCities(string? name,
        string? continent,
        string? country,
        string? searchQuery,
        string? orderBy,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (pageSize > _maxCitiesPageSize)
        {
            pageSize = _maxCitiesPageSize;
        }

        var (cityEntities, paginationMetadata) = await cityInfoRepository.GetCitiesReadOnlyAsync(name,
            continent,
            country,
            searchQuery,
            orderBy,
            pageNumber,
            pageSize,
            cancellationToken);

        if (paginationMetadata != null)
        {
            Response.Headers.Append("X-Pagination",
                JsonSerializer.Serialize(paginationMetadata, JsonSerializerOptions.Web));
        }

        return Ok(mapper.Map<IEnumerable<CityWithoutPointsOfInterestDto>>(cityEntities));
    }

    [HttpGet("{cityId}", Name = "GetCity")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetCity(int cityId,
        bool includePointsOfInterest = false,
        CancellationToken cancellationToken = default)
    {
        var city = await cityInfoRepository.GetCityAsync(cityId,
            includePointsOfInterest,
            cancellationToken);

        if (city == null)
        {
            return NotFound();
        }

        if (includePointsOfInterest)
        {
            return Ok(mapper.Map<CityDto>(city));
        }

        return Ok(mapper.Map<CityWithoutPointsOfInterestDto>(city));
    }

    [HttpPost]
    public async Task<ActionResult<CityWithoutPointsOfInterestDto>> CreateCity(CityForCreationDto city, CancellationToken cancellationToken = default)
    {
        var result = await cityService.CreateCityAsync(city, cancellationToken);

        if (!result.Success)
        {
            return ToErrorResponse(result);
        }

        return CreatedAtRoute("GetCity",
            new { cityId = result.City!.Id },
                result.City);
    }

    [HttpPut("{cityId}")]
    public async Task<ActionResult> UpdateCity(int cityId, CityForUpdateDto city, CancellationToken cancellationToken = default)
    {
        var result = await cityService.UpdateCityAsync(cityId, city, cancellationToken);

        if (!result.Success)
        {
            return ToErrorResponse(result);
        }

        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{cityId}")]
    public async Task<ActionResult> DeleteCity(int cityId, CancellationToken cancellationToken = default)
    {
        var result = await cityService.DeleteCityAsync(cityId, cancellationToken);

        if (!result.Success)
        {
            return ToErrorResponse(result);
        }

        return NoContent();
    }

    private ActionResult ToErrorResponse(CityOperationResult result)
    {
        return result.ErrorType switch
        {
            CityErrorType.NotFound => NotFound(),
            CityErrorType.NameAlreadyExists => Problem(
                title: result.ErrorMessage,
                statusCode: StatusCodes.Status409Conflict),
            _ => Problem(statusCode: StatusCodes.Status500InternalServerError)
        };
    }
}
