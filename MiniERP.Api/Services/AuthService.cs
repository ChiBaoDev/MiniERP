using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using MiniERP.Api.DTOs.Auth;
using MiniERP.Api.Models;
using MiniERP.Api.Repositories;

namespace MiniERP.Api.Services;

public class AuthService
{
    private readonly AuthRepository _repository;
    private readonly IConfiguration _configuration;
    private readonly PasswordHasher<User> _passwordHasher;


    public AuthService(
        AuthRepository repository,
        IConfiguration configuration)
    {
        _repository = repository;
        _configuration = configuration;
        _passwordHasher = new PasswordHasher<User>();
    }


    public async Task<ProfileResponseDto> Register(RegisterRequestDto dto)
    {
        var emailExists = await _repository.ExistsEmail(dto.Email);

        if (emailExists)
            throw new Exception("Email already exists");


        var user = new User
        {
            Email = dto.Email,
            FullName = dto.FullName
        };

        user.PasswordHash = _passwordHasher.HashPassword(
            user,
            dto.Password);

        await _repository.Add(user);


        return MapProfile(user);
    }


    public async Task<LoginResponseDto> Login(LoginRequestDto dto)
    {
        var user = await _repository.GetByEmail(dto.Email);

        if (user == null)
            throw new Exception("Invalid email or password");


        var passwordResult = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            dto.Password);

        if (passwordResult == PasswordVerificationResult.Failed)
            throw new Exception("Invalid email or password");


        return new LoginResponseDto
        {
            Token = GenerateJwtToken(user),
            UserId = user.Id,
            Email = user.Email,
            FullName = user.FullName,
            Roles = user.Roles
                .Select(role => NormalizeRole(role.Name))
                .ToList()
        };
    }


    public async Task<ProfileResponseDto> GetProfile(int userId)
    {
        var user = await _repository.GetById(userId);

        if (user == null)
            throw new Exception("User not found");


        return MapProfile(user);
    }


    private string GenerateJwtToken(User user)
    {
        var jwtSettings = _configuration.GetSection("Jwt");
        var jwtKey = jwtSettings["Key"]
            ?? throw new InvalidOperationException("JWT key is not configured. Set Jwt__Key environment variable.");

        var expiresInMinutes = int.TryParse(
            jwtSettings["ExpiresInMinutes"],
            out var minutes)
                ? minutes
                : 60;

        var userRoles = user.Roles
            .Select(role => NormalizeRole(role.Name))
            .Where(role => !string.IsNullOrWhiteSpace(role))
            .Distinct()
            .ToList();

        var claims = new List<Claim>
        {
            new Claim("UserId", user.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim("Email", user.Email),
            new Claim(ClaimTypes.Email, user.Email)
        };

        if (!string.IsNullOrEmpty(user.FullName))
        {
            claims.Add(new Claim(
                ClaimTypes.Name,
                user.FullName));
        }

        claims.AddRange(userRoles.Select(role =>
            new Claim("Role", role)));

        claims.AddRange(userRoles.Select(role =>
            new Claim(ClaimTypes.Role, role)));

        var signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey));

        var credentials = new SigningCredentials(
            signingKey,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiresInMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }


    private static string NormalizeRole(string role)
    {
        return role.Trim().ToUpperInvariant();
    }


    private ProfileResponseDto MapProfile(User user)
    {
        return new ProfileResponseDto
        {
            Id = user.Id,
            Email = user.Email,
            FullName = user.FullName,
            CreatedAt = user.CreatedAt,
            Roles = user.Roles
                .Select(role => NormalizeRole(role.Name))
                .ToList()
        };
    }
}
