using FuelGo.Api.Application.DTOs.Operators;
using FuelGo.Api.Application.Interfaces;
using FuelGo.Api.Domain.Constants;
using FuelGo.Api.Domain.Entities;
using FuelGo.Api.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FuelGo.Api.Infrastructure.Services;

public class UserManagementService : IUserManagementService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AppDbContext _context;

    public UserManagementService(
        UserManager<ApplicationUser> userManager,
        AppDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    public async Task AssignOperatorToStationAsync(AssignOperatorDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.UserId))
            throw new ArgumentException("UserId bo'sh bo'lishi mumkin emas.");

        if (dto.StationId <= 0)
            throw new ArgumentException("StationId noto'g'ri.");

        var user = await _userManager.Users
            .FirstOrDefaultAsync(x => x.Id == dto.UserId);

        if (user == null)
            throw new KeyNotFoundException("User topilmadi.");

        var stationExists = await _context.Stations
            .AnyAsync(x => x.Id == dto.StationId);

        if (!stationExists)
            throw new KeyNotFoundException("Station topilmadi.");

        var roles = await _userManager.GetRolesAsync(user);

        if (!roles.Contains(Roles.Operator))
            throw new InvalidOperationException("Bu foydalanuvchi Operator emas.");

        user.StationId = dto.StationId;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(x => x.Description));
            throw new InvalidOperationException($"Operator stationga biriktirilmadi: {errors}");
        }
    }
}