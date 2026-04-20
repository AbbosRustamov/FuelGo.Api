using FuelGo.Api.Application.DTOs.Stations;

namespace FuelGo.Api.Application.Interfaces;

public interface IStationService
{
    Task<List<StationResponseDto>> GetAllAsync();
    Task<StationResponseDto> GetByIdAsync(int id);
    Task<StationResponseDto> CreateAsync(CreateStationDto dto);

    Task UpdateFuelAsync(int stationId, UpdateFuelDto dto);
    Task UpdateQueueAsync(int stationId, UpdateQueueDto dto);
    Task UpdateStationFuelAsync(int stationId, UpdateStationFuelDto dto, string currentUserId);

    Task<List<NearestStationDto>> GetNearestStationsAsync(
        double latitude,
        double longitude,
        int take = 10);

    Task<List<RankedStationDto>> GetRankedStationsAsync(RankedStationsFilterDto filter);
}