using FuelGo.Api.Application.DTOs.Stations;
using FuelGo.Api.Application.Interfaces;
using FuelGo.Api.Domain.Constants;
using FuelGo.Api.Domain.Entities;
using FuelGo.Api.Domain.Enums;
using FuelGo.Api.Helpers;
using FuelGo.Api.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FuelGo.Api.Infrastructure.Services;

public class StationService : IStationService
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IAuditService _auditService;
    private readonly IStationCacheService _stationCacheService;
    private readonly ICurrentUserService _currentUserService;

    public StationService(
        AppDbContext context,
        UserManager<ApplicationUser> userManager,
        IAuditService auditService,
        IStationCacheService stationCacheService,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _userManager = userManager;
        _auditService = auditService;
        _stationCacheService = stationCacheService;
        _currentUserService = currentUserService;
    }

    public async Task<List<StationResponseDto>> GetAllAsync()
    {
        var stations = await _context.Stations
            .Include(x => x.StationFuels)
                .ThenInclude(x => x.FuelType)
            .OrderBy(x => x.Name)
            .ToListAsync();

        return stations.Select(MapToStationResponseDto).ToList();
    }

    public async Task<StationResponseDto> GetByIdAsync(int id)
    {
        var station = await _context.Stations
            .Include(x => x.StationFuels)
                .ThenInclude(x => x.FuelType)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (station == null)
            throw new KeyNotFoundException("Station topilmadi.");

        return MapToStationResponseDto(station);
    }

    public async Task<StationResponseDto> CreateAsync(CreateStationDto dto)
    {
        var station = new Station
        {
            Name = dto.Name.Trim(),
            Address = dto.Address.Trim(),
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            IsActive = true
        };

        _context.Stations.Add(station);
        await _context.SaveChangesAsync();

        ClearStationCaches();

        return MapToStationResponseDto(station);
    }

    public async Task UpdateFuelAsync(int stationId, UpdateFuelDto dto)
    {
        await CheckOperatorAccessAsync(stationId);

        var stationFuel = await _context.StationFuels
            .FirstOrDefaultAsync(x =>
                x.StationId == stationId &&
                x.FuelTypeId == dto.FuelTypeId);

        if (stationFuel == null)
            throw new KeyNotFoundException("Station fuel topilmadi.");

        stationFuel.Price = dto.Price;
        stationFuel.Status = dto.Status;
        stationFuel.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        ClearStationCaches();
    }

    public async Task UpdateQueueAsync(int stationId, UpdateQueueDto dto)
    {
        await CheckOperatorAccessAsync(stationId);

        var stationFuel = await _context.StationFuels
            .FirstOrDefaultAsync(x =>
                x.StationId == stationId &&
                x.FuelTypeId == dto.FuelTypeId);

        if (stationFuel == null)
            throw new KeyNotFoundException("Station fuel topilmadi.");

        stationFuel.QueueLength = dto.QueueLength;
        stationFuel.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        ClearStationCaches();
    }

    public async Task UpdateStationFuelAsync(int stationId, UpdateStationFuelDto dto, string currentUserId)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == currentUserId);
        if (user == null)
            throw new UnauthorizedAccessException("Foydalanuvchi topilmadi.");

        var roles = await _userManager.GetRolesAsync(user);

        if (roles.Contains(Roles.Operator) && user.StationId != stationId)
            throw new UnauthorizedAccessException("Operator faqat o'z stationini boshqara oladi.");

        var station = await _context.Stations.FirstOrDefaultAsync(x => x.Id == stationId);
        if (station == null)
            throw new KeyNotFoundException("Station topilmadi.");

        foreach (var fuelDto in dto.Fuels)
        {
            var fuelTypeExists = await _context.FuelTypes.AnyAsync(x => x.Id == fuelDto.FuelTypeId);
            if (!fuelTypeExists)
                throw new KeyNotFoundException($"FuelTypeId {fuelDto.FuelTypeId} topilmadi.");

            var stationFuel = await _context.StationFuels
                .FirstOrDefaultAsync(x =>
                    x.StationId == stationId &&
                    x.FuelTypeId == fuelDto.FuelTypeId);

            if (stationFuel == null)
            {
                stationFuel = new StationFuel
                {
                    StationId = stationId,
                    FuelTypeId = fuelDto.FuelTypeId,
                    Price = fuelDto.Price,
                    Status = (FuelStatus)fuelDto.Status,
                    QueueLength = fuelDto.QueueLength,
                    UpdatedAtUtc = DateTime.UtcNow
                };

                _context.StationFuels.Add(stationFuel);
            }
            else
            {
                stationFuel.Price = fuelDto.Price;
                stationFuel.Status = (FuelStatus)fuelDto.Status;
                stationFuel.QueueLength = fuelDto.QueueLength;
                stationFuel.UpdatedAtUtc = DateTime.UtcNow;
            }
        }

        await _context.SaveChangesAsync();

        ClearStationCaches();

        await _auditService.LogAsync(
            userId: user.Id,
            userEmail: user.Email ?? user.PhoneNumber ?? string.Empty,
            action: "UPDATE_STATION_FUEL",
            entityName: "StationFuel",
            entityId: stationId.ToString(),
            oldValues: null,
            newValues: dto,
            details: "Station fuel ma'lumotlari yangilandi."
        );
    }

    public async Task<List<NearestStationDto>> GetNearestStationsAsync(
        double latitude,
        double longitude,
        int take = 10)
    {
        if (take <= 0)
            take = 10;

        var cacheKey = $"nearest:{latitude:F4}:{longitude:F4}:{take}";

        var cached = _stationCacheService.Get<List<NearestStationDto>>(cacheKey);
        if (cached is not null)
            return cached;

        var stations = await _context.Stations
            .Include(x => x.StationFuels)
                .ThenInclude(x => x.FuelType)
            .Where(x => x.IsActive)
            .ToListAsync();

        var result = stations
            .Select(station =>
            {
                var distanceKm = DistanceHelper.CalculateDistance(
                    latitude,
                    longitude,
                    station.Latitude,
                    station.Longitude);

                return new NearestStationDto
                {
                    StationId = station.Id,
                    StationName = station.Name,
                    Address = station.Address,
                    Latitude = station.Latitude,
                    Longitude = station.Longitude,
                    DistanceKm = Math.Round(distanceKm, 2),
                    Fuels = station.StationFuels
                        .OrderBy(x => x.FuelTypeId)
                        .Select(x => new StationFuelItemDto
                        {
                            FuelTypeId = x.FuelTypeId,
                            FuelTypeName = x.FuelType.Name,
                            Price = x.Price,
                            Status = x.Status,
                            QueueLength = x.QueueLength,
                            UpdatedAtUtc = x.UpdatedAtUtc
                        })
                        .ToList()
                };
            })
            .OrderBy(x => x.DistanceKm)
            .Take(take)
            .ToList();

        _stationCacheService.Set(cacheKey, result, TimeSpan.FromMinutes(2));

        return result;
    }

    public async Task<List<RankedStationDto>> GetRankedStationsAsync(RankedStationsFilterDto filter)
    {
        if (filter.FuelTypeId <= 0)
            throw new ArgumentException("FuelTypeId noto'g'ri.");

        if (filter.Take <= 0)
            filter.Take = 10;

        if (filter.Take > 50)
            filter.Take = 50;

        var cacheKey =
            $"ranked:{filter.Latitude:F4}:{filter.Longitude:F4}:{filter.FuelTypeId}:{filter.Status}:{filter.MaxPrice}:{filter.Take}";

        var cached = _stationCacheService.Get<List<RankedStationDto>>(cacheKey);
        if (cached is not null)
            return cached;

        var query = _context.StationFuels
            .Include(x => x.Station)
            .Include(x => x.FuelType)
            .Where(x => x.Station.IsActive && x.FuelTypeId == filter.FuelTypeId)
            .AsQueryable();

        if (filter.Status.HasValue)
        {
            var statusEnum = (FuelStatus)filter.Status.Value;
            query = query.Where(x => x.Status == statusEnum);
        }

        if (filter.MaxPrice.HasValue)
        {
            query = query.Where(x => x.Price <= filter.MaxPrice.Value);
        }

        var stationFuels = await query.ToListAsync();

        if (!stationFuels.Any())
            return new List<RankedStationDto>();

        var rawData = stationFuels
            .Select(x => new
            {
                Fuel = x,
                DistanceKm = DistanceHelper.CalculateDistance(
                    filter.Latitude,
                    filter.Longitude,
                    x.Station.Latitude,
                    x.Station.Longitude)
            })
            .ToList();

        var maxDistance = rawData.Max(x => x.DistanceKm);
        var maxPrice = rawData.Max(x => (double)x.Fuel.Price);
        var maxQueue = rawData.Max(x => x.Fuel.QueueLength);

        var rankedStations = rawData
            .Select(x =>
            {
                var normalizedDistance = Normalize(x.DistanceKm, maxDistance);
                var normalizedPrice = Normalize((double)x.Fuel.Price, maxPrice);
                var normalizedQueue = Normalize(x.Fuel.QueueLength, maxQueue);

                var statusPenalty = x.Fuel.Status switch
                {
                    FuelStatus.Available => 0.0,
                    FuelStatus.Low => 0.5,
                    FuelStatus.Unavailable => 1.0,
                    _ => 1.0
                };

                var score =
                    (normalizedDistance * 0.4) +
                    (normalizedPrice * 0.3) +
                    (normalizedQueue * 0.2) +
                    (statusPenalty * 0.1);

                return new RankedStationDto
                {
                    StationId = x.Fuel.StationId,
                    StationName = x.Fuel.Station.Name,
                    Address = x.Fuel.Station.Address,
                    Latitude = x.Fuel.Station.Latitude,
                    Longitude = x.Fuel.Station.Longitude,
                    DistanceKm = Math.Round(x.DistanceKm, 2),
                    FuelTypeId = x.Fuel.FuelTypeId,
                    FuelTypeName = x.Fuel.FuelType.Name,
                    Price = x.Fuel.Price,
                    QueueLength = x.Fuel.QueueLength,
                    Status = (int)x.Fuel.Status,
                    StatusText = GetStatusText(x.Fuel.Status),
                    Score = Math.Round(score, 4),
                    Recommendation = GetRecommendation(score)
                };
            })
            .OrderBy(x => x.Score)
            .ThenBy(x => x.DistanceKm)
            .ThenBy(x => x.Price)
            .Take(filter.Take)
            .ToList();

        _stationCacheService.Set(cacheKey, rankedStations, TimeSpan.FromMinutes(2));

        return rankedStations;
    }

    private async Task CheckOperatorAccessAsync(int stationId)
    {
        if (!_currentUserService.IsAuthenticated)
            throw new UnauthorizedAccessException("Foydalanuvchi login qilmagan.");

        var currentUserId = _currentUserService.UserId;
        if (string.IsNullOrWhiteSpace(currentUserId))
            throw new UnauthorizedAccessException("Foydalanuvchi aniqlanmadi.");

        var currentUser = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == currentUserId);
        if (currentUser == null)
            throw new UnauthorizedAccessException("Foydalanuvchi topilmadi.");

        var roles = await _userManager.GetRolesAsync(currentUser);

        if (roles.Contains(Roles.SuperAdmin) || roles.Contains(Roles.Admin))
            return;

        if (roles.Contains(Roles.Operator))
        {
            if (currentUser.StationId != stationId)
                throw new UnauthorizedAccessException("Siz faqat o'z stationingizni boshqara olasiz.");

            return;
        }

        throw new UnauthorizedAccessException("Sizda bu amalni bajarishga ruxsat yo'q.");
    }

    private void ClearStationCaches()
    {
        _stationCacheService.RemoveByPrefix("nearest:");
        _stationCacheService.RemoveByPrefix("ranked:");
    }

    private static StationResponseDto MapToStationResponseDto(Station station)
    {
        return new StationResponseDto
        {
            Id = station.Id,
            Name = station.Name,
            Address = station.Address,
            Latitude = station.Latitude,
            Longitude = station.Longitude,
            IsActive = station.IsActive,
            Fuels = station.StationFuels
                .OrderBy(x => x.FuelTypeId)
                .Select(x => new StationFuelItemDto
                {
                    FuelTypeId = x.FuelTypeId,
                    FuelTypeName = x.FuelType.Name,
                    Price = x.Price,
                    Status = x.Status,
                    QueueLength = x.QueueLength,
                    UpdatedAtUtc = x.UpdatedAtUtc
                })
                .ToList()
        };
    }

    private static double Normalize(double value, double max)
    {
        if (max <= 0)
            return 0;

        return value / max;
    }

    private static string GetRecommendation(double score)
    {
        if (score <= 0.25)
            return "Best";

        if (score <= 0.50)
            return "Good";

        if (score <= 0.75)
            return "Average";

        return "Bad";
    }

    private static string GetStatusText(FuelStatus status)
    {
        return status switch
        {
            FuelStatus.Available => "Available",
            FuelStatus.Low => "Low",
            FuelStatus.Unavailable => "Unavailable",
            _ => "Unknown"
        };
    }
}