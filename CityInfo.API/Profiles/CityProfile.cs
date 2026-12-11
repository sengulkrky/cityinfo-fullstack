using AutoMapper;

namespace CityInfo.API.Profiles;

public class CityProfile : Profile
{
    public CityProfile()
    {
        CreateMap<Entities.City, Models.CityWithoutPointsOfInterestDto>();
        CreateMap<Entities.City, Models.CityDto>();
        CreateMap<Models.CityForCreationDto, Entities.City>();
        CreateMap<Models.CityForUpdateDto, Entities.City>();
    }
}
