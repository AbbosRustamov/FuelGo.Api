using System.Text.Json;
using FuelGo.Api.Application.Interfaces;
using FuelGo.Api.Domain.Entities;
using FuelGo.Api.Infrastructure.Persistence;

namespace FuelGo.Api.Infrastructure.Services;

public class AuditService : IAuditService
{
    private readonly AppDbContext _context;

    public AuditService(AppDbContext context)
    {
        _context = context;
    }

    public async Task LogAsync(
        string userId,
        string userEmail,
        string action,
        string entityName,
        string entityId,
        object? oldValues,
        object? newValues,
        string details)
    {
        var log = new AuditLog
        {
            UserId = userId,
            UserEmail = userEmail,
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            OldValues = oldValues == null ? string.Empty : JsonSerializer.Serialize(oldValues),
            NewValues = newValues == null ? string.Empty : JsonSerializer.Serialize(newValues),
            Details = details,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.AuditLogs.Add(log);
        await _context.SaveChangesAsync();
    }
}