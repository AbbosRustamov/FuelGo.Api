namespace FuelGo.Api.Application.Interfaces;

public interface ICurrentUserService
{
    string? UserId { get; }
    string? PhoneNumber { get; }
    string? FullName { get; }
    int? StationId { get; }
    bool IsAuthenticated { get; }
}