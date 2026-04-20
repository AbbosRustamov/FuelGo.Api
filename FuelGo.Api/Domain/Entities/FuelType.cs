namespace FuelGo.Api.Domain.Entities;

public class FuelType
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;

    public ICollection<StationFuel> StationFuels { get; set; } = new List<StationFuel>();
}