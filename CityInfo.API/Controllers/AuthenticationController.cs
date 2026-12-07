using CityInfo.API.Models;
using CityInfo.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace CityInfo.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthenticationController(IUserService userService) : ControllerBase
{
    [HttpPost("authenticate")]
    public async Task<ActionResult<AuthenticationResponseDto>> Authenticate(AuthenticationRequestDto authenticationRequest, CancellationToken cancellationToken)
    {
        var response = await userService.LoginAsync(authenticationRequest, cancellationToken);

        if (response is null)
        {
            return Unauthorized();
        }

        return Ok(response);
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserDto>> Register(UserForRegistrationDto userToRegister, CancellationToken cancellationToken)
    {
        var result = await userService.RegisterAsync(userToRegister, cancellationToken);

        if (!result.Success)
        {
            return Problem(
                title: result.ErrorMessage,
                statusCode: StatusCodes.Status409Conflict);
        }

        return Ok(result.User);
    }
}
