using Microsoft.AspNetCore.Identity;

namespace FuelGo.Api.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;

    public int? StationId { get; set; }
    public Station? Station { get; set; }

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}