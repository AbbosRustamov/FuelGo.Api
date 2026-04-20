using System.Security.Claims;
using FuelGo.Api.Application.Interfaces;
using FuelGo.Api.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FuelGo.Api.Infrastructure.Security;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly UserManager<ApplicationUser> _userManager;

    public CurrentUserService(
        IHttpContextAccessor httpContextAccessor,
        UserManager<ApplicationUser> userManager)
    {
        _httpContextAccessor = httpContextAccessor;
        _userManager = userManager;
    }

    public string? UserId =>
        _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

    public string? PhoneNumber =>
        _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.MobilePhone);

    public string? FullName =>
        _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.Name);

    public bool IsAuthenticated =>
        _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

    public int? StationId
    {
        get
        {
            if (string.IsNullOrWhiteSpace(UserId))
                return null;

            return _userManager.Users
                .AsNoTracking()
                .Where(x => x.Id == UserId)
                .Select(x => x.StationId)
                .FirstOrDefault();
        }
    }
}