namespace FuelGo.Api.Domain.Entities;

public class Station
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<StationFuel> StationFuels { get; set; } = new List<StationFuel>();
}