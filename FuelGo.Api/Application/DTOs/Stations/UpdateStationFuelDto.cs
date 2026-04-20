namespace FuelGo.Api.Application.DTOs.Stations;

public class UpdateStationFuelDto
{
    public List<UpdateStationFuelItemDto> Fuels { get; set; } = new();
}

public class UpdateStationFuelItemDto
{
    public int FuelTypeId { get; set; }
    public decimal Price { get; set; }
    public int Status { get; set; }
    public int QueueLength { get; set; }
}