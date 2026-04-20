using FuelGo.Api.Application.DTOs.Operators;
using FuelGo.Api.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FuelGo.Api.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserManagementController : ControllerBase
{
    private readonly IUserManagementService _userManagementService;

    public UserManagementController(IUserManagementService userManagementService)
    {
        _userManagementService = userManagementService;
    }

    /// <summary>
    /// Operatorni stationga biriktirish
    /// Faqat Admin va SuperAdmin
    /// </summary>
    [HttpPut("assign-operator-station")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> AssignOperatorToStation([FromBody] AssignOperatorDto dto)
    {
        await _userManagementService.AssignOperatorToStationAsync(dto);

        return Ok(new
        {
            message = "Operator stationga muvaffaqiyatli biriktirildi."
        });
    }
}