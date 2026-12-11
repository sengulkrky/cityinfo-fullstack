namespace CityInfo.API.Models;

public class CityOperationResult
{
    public bool Success { get; private set; }
    public CityErrorType ErrorType { get; private set; }
    public string? ErrorMessage { get; private set; }
    public CityWithoutPointsOfInterestDto? City { get; private set; }

    public static CityOperationResult Successful(CityWithoutPointsOfInterestDto? city = null) =>
        new()
        {
            Success = true,
            ErrorType = CityErrorType.None,
            City = city
        };

    public static CityOperationResult NotFound() =>
        new()
        {
            Success = false,
            ErrorType = CityErrorType.NotFound,
            ErrorMessage = "City not found."
        };

    public static CityOperationResult NameAlreadyExists() =>
        new()
        {
            Success = false,
            ErrorType = CityErrorType.NameAlreadyExists,
            ErrorMessage = "A city with this name already exists."
        };
}
