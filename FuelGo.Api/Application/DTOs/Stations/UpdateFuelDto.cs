using FuelGo.Api.Domain.Enums;

namespace FuelGo.Api.Application.DTOs.Stations;

public class UpdateFuelDto
{
    public int FuelTypeId { get; set; }
    public decimal Price { get; set; }
    public FuelStatus Status { get; set; }
}