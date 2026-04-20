using FuelGo.Api.Domain.Enums;

namespace FuelGo.Api.Domain.Entities;

public class StationFuel
{
    public int Id { get; set; }

    public int StationId { get; set; }
    public Station Station { get; set; } = null!;

    public int FuelTypeId { get; set; }
    public FuelType FuelType { get; set; } = null!;

    public decimal Price { get; set; }

    public FuelStatus Status { get; set; } = FuelStatus.Available;

    public int QueueLength { get; set; }

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}