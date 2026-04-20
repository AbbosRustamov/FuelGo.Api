namespace FuelGo.Api.Application.Interfaces;

public interface IAuditService
{
    Task LogAsync(
        string userId,
        string userEmail,
        string action,
        string entityName,
        string entityId,
        object? oldValues,
        object? newValues,
        string details
    );
}