using FuelGo.Api.Domain.Constants;
using FuelGo.Api.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace FuelGo.Api.Infrastructure.Persistence.Seed;

public static class UserSeeder
{
    public static async Task SeedSuperAdminAsync(UserManager<ApplicationUser> userManager)
    {
        var email = "superadmin@fuelgo.uz";
        var password = "SuperAdmin123!";

        var existingUser = await userManager.FindByEmailAsync(email);
        if (existingUser != null) return;

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = "Super Admin",
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, password);

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, Roles.SuperAdmin);
        }
    }
}