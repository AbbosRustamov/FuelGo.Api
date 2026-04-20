namespace FuelGo.Api.Application.DTOs.Stations;

public class UpdateQueueDto
{
    public int FuelTypeId { get; set; }
    public int QueueLength { get; set; }
}