using FuelGo.Api.Domain.Constants;
using Microsoft.AspNetCore.Identity;

namespace FuelGo.Api.Infrastructure.Seed;

public static class RoleSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        var roles = new[]
        {
            Roles.SuperAdmin,
            Roles.Admin,
            Roles.Operator,
            Roles.User
        };

        foreach (var role in roles)
        {
            var exists = await roleManager.RoleExistsAsync(role);
            if (!exists)
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }
}