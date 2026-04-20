namespace FuelGo.Api.Application.DTOs.Stations;

public class NearbyStationsRequestDto
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public int Take { get; set; } = 10;
}