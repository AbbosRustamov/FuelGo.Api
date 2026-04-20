namespace FuelGo.Api.Application.DTOs.Stations;

public class NearestStationDto
{
    public int StationId { get; set; }
    public string StationName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double DistanceKm { get; set; }

    public List<StationFuelItemDto> Fuels { get; set; } = new();
}