using FuelGo.Api.Application.DTOs.Auth;
using FuelGo.Api.Application.Interfaces;
using FuelGo.Api.Domain.Constants;
using FuelGo.Api.Domain.Entities;
using FuelGo.Api.Infrastructure.Persistence;
using FuelGo.Api.Infrastructure.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FuelGo.Api.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AppDbContext _context;
    private readonly JwtService _jwtService;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        AppDbContext context,
        JwtService jwtService)
    {
        _userManager = userManager;
        _context = context;
        _jwtService = jwtService;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto)
    {
        ValidateRegisterRequest(dto);

        var normalizedPhone = NormalizePhone(dto.PhoneNumber);

        var existingUser = await _userManager.Users
            .FirstOrDefaultAsync(x => x.PhoneNumber == normalizedPhone);

        if (existingUser != null)
            throw new InvalidOperationException("Bu telefon raqam allaqachon mavjud.");

        var user = new ApplicationUser
        {
            UserName = normalizedPhone,
            PhoneNumber = normalizedPhone,
            FullName = dto.FullName.Trim(),
            PhoneNumberConfirmed = true
        };

        var createResult = await _userManager.CreateAsync(user, dto.Password);

        if (!createResult.Succeeded)
        {
            var errors = string.Join(", ", createResult.Errors.Select(x => x.Description));
            throw new InvalidOperationException(errors);
        }

        var roleResult = await _userManager.AddToRoleAsync(user, Roles.User);

        if (!roleResult.Succeeded)
        {
            var errors = string.Join(", ", roleResult.Errors.Select(x => x.Description));
            throw new InvalidOperationException(errors);
        }

        return await GenerateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
    {
        ValidateLoginRequest(dto);

        var normalizedPhone = NormalizePhone(dto.PhoneNumber);

        var user = await _userManager.Users
            .FirstOrDefaultAsync(x => x.PhoneNumber == normalizedPhone);

        if (user == null)
            throw new UnauthorizedAccessException("Telefon raqam yoki parol noto'g'ri.");

        var isPasswordValid = await _userManager.CheckPasswordAsync(user, dto.Password);

        if (!isPasswordValid)
            throw new UnauthorizedAccessException("Telefon raqam yoki parol noto'g'ri.");

        return await GenerateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto dto)
    {
        if (dto == null)
            throw new ArgumentNullException(nameof(dto));

        if (string.IsNullOrWhiteSpace(dto.RefreshToken))
            throw new InvalidOperationException("Refresh token bo'sh bo'lmasligi kerak.");

        var refreshToken = await _context.RefreshTokens
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Token == dto.RefreshToken);

        if (refreshToken == null)
            throw new UnauthorizedAccessException("Refresh token topilmadi.");

        if (!refreshToken.IsActive)
            throw new UnauthorizedAccessException("Refresh token faol emas.");

        refreshToken.RevokedAt = DateTime.UtcNow;

        var user = refreshToken.User;
        if (user == null)
            throw new UnauthorizedAccessException("Refresh token user topilmadi.");

        var roles = await _userManager.GetRolesAsync(user);
        var newAccessToken = _jwtService.GenerateAccessToken(user, roles);
        var newRefreshTokenValue = _jwtService.GenerateRefreshToken();

        var newRefreshToken = new RefreshToken
        {
            Token = newRefreshTokenValue,
            UserId = user.Id,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        try
        {
            _context.RefreshTokens.Add(newRefreshToken);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            throw new Exception("Refresh token saqlashda xato.", ex);
        }

        return new AuthResponseDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken.Token,
            UserId = user.Id,
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber ?? string.Empty,
            Roles = roles.ToList()
        };
    }

    public async Task RevokeRefreshTokenAsync(RevokeRefreshTokenRequestDto dto)
    {
        if (dto == null)
            throw new ArgumentNullException(nameof(dto));

        if (string.IsNullOrWhiteSpace(dto.RefreshToken))
            throw new InvalidOperationException("Refresh token bo'sh bo'lmasligi kerak.");

        var refreshToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(x => x.Token == dto.RefreshToken);

        if (refreshToken == null)
            throw new InvalidOperationException("Refresh token topilmadi.");

        if (refreshToken.RevokedAt != null)
            return;

        refreshToken.RevokedAt = DateTime.UtcNow;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            throw new Exception("Refresh token revoke qilishda xato.", ex);
        }
    }

    private async Task<AuthResponseDto> GenerateAuthResponseAsync(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var accessToken = _jwtService.GenerateAccessToken(user, roles);
        var refreshTokenValue = _jwtService.GenerateRefreshToken();

        var refreshToken = new RefreshToken
        {
            Token = refreshTokenValue,
            UserId = user.Id,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        try
        {
            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            throw new Exception("Login/Register paytida refresh token saqlashda xato.", ex);
        }

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken.Token,
            UserId = user.Id,
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber ?? string.Empty,
            Roles = roles.ToList()
        };
    }

    private static void ValidateRegisterRequest(RegisterRequestDto dto)
    {
        if (dto == null)
            throw new ArgumentNullException(nameof(dto));

        if (string.IsNullOrWhiteSpace(dto.FullName))
            throw new InvalidOperationException("FullName bo'sh bo'lmasligi kerak.");

        if (string.IsNullOrWhiteSpace(dto.PhoneNumber))
            throw new InvalidOperationException("PhoneNumber bo'sh bo'lmasligi kerak.");

        if (string.IsNullOrWhiteSpace(dto.Password))
            throw new InvalidOperationException("Password bo'sh bo'lmasligi kerak.");
    }

    private static void ValidateLoginRequest(LoginRequestDto dto)
    {
        if (dto == null)
            throw new ArgumentNullException(nameof(dto));

        if (string.IsNullOrWhiteSpace(dto.PhoneNumber))
            throw new InvalidOperationException("PhoneNumber bo'sh bo'lmasligi kerak.");

        if (string.IsNullOrWhiteSpace(dto.Password))
            throw new InvalidOperationException("Password bo'sh bo'lmasligi kerak.");
    }

    private static string NormalizePhone(string phone)
    {
        return phone
            .Replace(" ", "")
            .Replace("-", "")
            .Replace("(", "")
            .Replace(")", "")
            .Replace("+", "")
            .Trim();
    }
}   