namespace FuelGo.Api.Application.DTOs.Stations;

public class RankedStationsFilterDto
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public int FuelTypeId { get; set; }

    public int? Status { get; set; }
    public decimal? MaxPrice { get; set; }

    public int Take { get; set; } = 10;
}