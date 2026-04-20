using FuelGo.Api.Domain.Enums;

namespace FuelGo.Api.Application.DTOs.Stations;

public class StationFuelItemDto
{
    public int FuelTypeId { get; set; }
    public string FuelTypeName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public FuelStatus Status { get; set; }
    public int QueueLength { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}