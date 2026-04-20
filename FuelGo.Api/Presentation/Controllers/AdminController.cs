using FuelGo.Api.Application.DTOs.Operators;
using FuelGo.Api.Domain.Constants;
using FuelGo.Api.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
namespace FuelGo.Api.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = Policies.AdminOrSuperAdmin)]
public class AdminController : ControllerBase
{
    [HttpGet("dashboard")]
    public IActionResult Dashboard()
    {
        return Ok(new
        {
            Message = "Admin dashboard"
        });
    }
}