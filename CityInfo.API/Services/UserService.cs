using AutoMapper;
using CityInfo.API.Entities;
using CityInfo.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace CityInfo.API.Services;

public class UserService(IUserRepository userRepository, 
    IPasswordHasher<User> passwordHasher, 
    IMapper mapper,
    IConfiguration configuration) : IUserService
{
    public async Task<UserRegistrationResult> RegisterAsync(UserForRegistrationDto userForRegistration, CancellationToken cancellationToken)
    {
        // 1. bestaat de gebruikersnaam al?
        if (await userRepository.UserNameExistsAsync(userForRegistration.UserName, cancellationToken))
        {
            return UserRegistrationResult.Failed("This username is already taken.");
        }

        // 2. nieuwe user aanmaken (zonder wachtwoord)
        var user = new User
        {
            UserName = userForRegistration.UserName.Trim().ToLowerInvariant(),
            FirstName = userForRegistration.FirstName.Trim(),
            LastName = userForRegistration.LastName.Trim()
        };

        // 3. wachtwoord hashen
        user.PasswordHash = passwordHasher.HashPassword(user, userForRegistration.Password);

        // 4. opslaan
        userRepository.AddUser(user);
        await userRepository.SaveChangesAsync(cancellationToken);

        // 5. na het opslaan mappen → Id is nu ingevuld
        var userToReturn = mapper.Map<UserDto>(user);
        return UserRegistrationResult.Successful(userToReturn);
    }

    public async Task<AuthenticationResponseDto?> LoginAsync(AuthenticationRequestDto credentials, CancellationToken cancellationToken)
    {
        // 1. haal user op
        var user = await userRepository.GetUserByUserNameAsync(credentials.UserName, cancellationToken);

        // 2. bestaat de user?
        if (user is null)
        {
            return null;
        }

        // 3. verifieer wachtwoord
        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, credentials.Password);

        if (result == PasswordVerificationResult.Failed)
        {
            return null;
        }

        // 4. token maken en teruggeven
        return new AuthenticationResponseDto { Token = GenerateToken(user) };
    }

    private string GenerateToken(User user)
    {
        var claimsForToken = new List<Claim>
        {
            new("sub", user.Id.ToString()),
            new("given_name", user.FirstName),
            new("family_name", user.LastName),
            new(ClaimTypes.Role, user.Role)
        };

        var securityKey = new SymmetricSecurityKey(
            Convert.FromBase64String(configuration["Authentication:SecretForKey"]
                ?? throw new InvalidOperationException("Authentication:SecretForKey is missing from configuration.")));

        var signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var jwtSecurityToken = new JwtSecurityToken(
            configuration["Authentication:Issuer"],
            configuration["Authentication:Audience"],
            claimsForToken,
            DateTime.UtcNow,
            DateTime.UtcNow.AddHours(1),
            signingCredentials);

        return new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
    }
}
