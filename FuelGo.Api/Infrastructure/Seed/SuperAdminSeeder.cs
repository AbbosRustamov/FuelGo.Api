using FuelGo.Api.Domain.Constants;
using FuelGo.Api.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FuelGo.Api.Infrastructure.Seed;

public static class SuperAdminSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        const string phoneNumber = "998900000001";
        const string password = "Admin123!";
        const string fullName = "Super Admin";

        var existingUser = await userManager.Users
            .FirstOrDefaultAsync(x => x.PhoneNumber == phoneNumber);

        if (existingUser != null)
        {
            var roles = await userManager.GetRolesAsync(existingUser);

            if (!roles.Contains(Roles.SuperAdmin))
            {
                await userManager.AddToRoleAsync(existingUser, Roles.SuperAdmin);
            }

            return;
        }

        var superAdmin = new ApplicationUser
        {
            UserName = phoneNumber,
            PhoneNumber = phoneNumber,
            FullName = fullName,
            PhoneNumberConfirmed = true
        };

        var createResult = await userManager.CreateAsync(superAdmin, password);

        if (!createResult.Succeeded)
        {
            var errors = string.Join(", ", createResult.Errors.Select(x => x.Description));
            throw new InvalidOperationException($"SuperAdmin yaratilmadi: {errors}");
        }

        var roleResult = await userManager.AddToRoleAsync(superAdmin, Roles.SuperAdmin);

        if (!roleResult.Succeeded)
        {
            var errors = string.Join(", ", roleResult.Errors.Select(x => x.Description));
            throw new InvalidOperationException($"SuperAdmin role biriktirilmadi: {errors}");
        }
    }
}