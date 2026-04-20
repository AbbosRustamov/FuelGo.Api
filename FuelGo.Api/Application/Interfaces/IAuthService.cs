using FuelGo.Api.Application.DTOs.Auth;

namespace FuelGo.Api.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);
    Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto dto);
    Task RevokeRefreshTokenAsync(RevokeRefreshTokenRequestDto dto);
}