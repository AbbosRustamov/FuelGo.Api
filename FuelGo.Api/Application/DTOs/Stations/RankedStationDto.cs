namespace FuelGo.Api.Application.DTOs.Stations;

public class RankedStationDto
{
    public int StationId { get; set; }
    public string StationName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public double DistanceKm { get; set; }

    public int FuelTypeId { get; set; }
    public string FuelTypeName { get; set; } = string.Empty;

    public decimal Price { get; set; }
    public int QueueLength { get; set; }

    public int Status { get; set; }
    public string StatusText { get; set; } = string.Empty;

    public double Score { get; set; }
    public string Recommendation { get; set; } = string.Empty;
}