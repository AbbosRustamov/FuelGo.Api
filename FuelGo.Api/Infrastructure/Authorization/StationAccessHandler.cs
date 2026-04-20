using System.Security.Claims;
using FuelGo.Api.Domain.Constants;
using FuelGo.Api.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace FuelGo.Api.Infrastructure.Authorization;

public class StationAccessHandler : AuthorizationHandler<StationAccessRequirement, int>
{
    private readonly UserManager<ApplicationUser> _userManager;

    public StationAccessHandler(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        StationAccessRequirement requirement,
        int stationId)
    {
        if (context.User.IsInRole(Roles.SuperAdmin) || context.User.IsInRole(Roles.Admin))
        {
            context.Succeed(requirement);
            return;
        }

        if (!context.User.IsInRole(Roles.Operator))
            return;

        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return;

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return;

        if (user.StationId == stationId)
        {
            context.Succeed(requirement);
        }
    }
}