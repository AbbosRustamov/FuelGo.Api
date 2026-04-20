namespace FuelGo.Api.Domain.Entities;

public class PriceHistory
{
    public Guid Id { get; set; }
    public int StationId { get; set; }
    public string FuelType { get; set; } = string.Empty;

    public decimal Price { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}