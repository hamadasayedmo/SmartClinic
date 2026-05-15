using BCrypt.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SmartClinic.Application.Common.Responses;
using SmartClinic.Application.DTOs.User;
using SmartClinic.Application.Interfaces.Repositories;
using SmartClinic.Application.Interfaces.Services.UserAuth;
using SmartClinic.Domain.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SmartClinic.Application.Services.UserAuth;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _config;

    public AuthService(IUnitOfWork unitOfWork, IConfiguration config)
    {
        _unitOfWork = unitOfWork;
        _config = config;
    }

    #region Register
    public async Task<ApiResponse<string>> RegisterAsync(RegisterDto dto)
    {
        var existingUser = await _unitOfWork.Users
            .GetAllAsync(x => x.Email == dto.Email);

        if (existingUser.Any())
        {
            return new ApiResponse<string>
            {
                Success = false,
                Message = "Email already exists"
            };
        }

        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = dto.Role
        };

        await _unitOfWork.Users.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return new ApiResponse<string>
        {
            Success = true,
            Message = "User registered successfully"
        };
    }
    #endregion
    private string GenerateRefreshToken()
    {
        return Convert.ToBase64String(Guid.NewGuid().ToByteArray());
    }

    #region Login
    public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto)
    {
        var user = (await _unitOfWork.Users.GetAllAsync(x => x.Email == dto.Email))
            .FirstOrDefault();

        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            return new ApiResponse<AuthResponseDto>
            {
                Success = false,
                Message = "Invalid email or password"
            };
        }

        var (token, expiresAt) = GenerateJwtToken(user);

        var refreshToken = GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync();

        return new ApiResponse<AuthResponseDto>
        {
            Success = true,
            Message = "Login successful",
            Data = new AuthResponseDto
            {
                Token = token,
                RefreshToken = refreshToken,
                ExpiresAt = expiresAt,
                Name = user.Name,
                Role = user.Role.ToString()
            }
        };
    }
    #endregion

    #region JWT Generator
    private (string token, DateTime expiresAt) GenerateJwtToken(User user)
    {
        var jwtKey = _config["Jwt:Key"]
            ?? throw new Exception("JWT Key missing in configuration");

        var expiryMinutes = _config["Jwt:ExpiryInMinutes"] != null
            ? Convert.ToDouble(_config["Jwt:ExpiryInMinutes"])
            : 5;

        var expiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: expiresAt,
            signingCredentials: creds
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        return (tokenString, expiresAt);
    }
    #endregion


    public async Task<ApiResponse<AuthResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto dto)
    {
        var user = (await _unitOfWork.Users.GetAllAsync())
            .FirstOrDefault(x => x.RefreshToken == dto.RefreshToken);

        if (user == null || user.RefreshTokenExpiryTime < DateTime.UtcNow)
        {
            return new ApiResponse<AuthResponseDto>
            {
                Success = false,
                Message = "Invalid refresh token"
            };
        }

        var (newToken, expiresAt) = GenerateJwtToken(user);
        var newRefreshToken = GenerateRefreshToken();

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync();

        return new ApiResponse<AuthResponseDto>
        {
            Success = true,
            Message = "Token refreshed successfully",
            Data = new AuthResponseDto
            {
                Token = newToken,
                RefreshToken = newRefreshToken,
                ExpiresAt = expiresAt,
                Name = user.Name,
                Role = user.Role.ToString()
            }
        };
    }
}