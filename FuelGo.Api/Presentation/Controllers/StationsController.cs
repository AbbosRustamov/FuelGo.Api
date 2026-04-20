using System.Security.Claims;
using FuelGo.Api.Application.DTOs.Stations;
using FuelGo.Api.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FuelGo.Api.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StationsController : ControllerBase
{
    private readonly IStationService _stationService;

    public StationsController(IStationService stationService)
    {
        _stationService = stationService;
    }

    /// <summary>
    /// Barcha stationlarni olish
    /// Public endpoint
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
    {
        var result = await _stationService.GetAllAsync();
        return Ok(result);
    }

    /// <summary>
    /// Bitta stationni id bo'yicha olish
    /// Public endpoint
    /// </summary>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _stationService.GetByIdAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// Yangi station yaratish
    /// Faqat Admin va SuperAdmin
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Create([FromBody] CreateStationDto dto)
    {
        var result = await _stationService.CreateAsync(dto);
        return Ok(result);
    }

    /// <summary>
    /// Oddiy fuel update: price + status
    /// Operator, Admin, SuperAdmin
    /// </summary>
    [HttpPut("{stationId:int}/fuel/simple")]
    [Authorize(Roles = "Operator,Admin,SuperAdmin")]
    public async Task<IActionResult> UpdateFuelSimple(
        int stationId,
        [FromBody] UpdateFuelDto dto)
    {
        await _stationService.UpdateFuelAsync(stationId, dto);

        return Ok(new
        {
            message = "Fuel narxi va status yangilandi."
        });
    }

    /// <summary>
    /// Queue update
    /// Operator, Admin, SuperAdmin
    /// </summary>
    [HttpPut("{stationId:int}/queue")]
    [Authorize(Roles = "Operator,Admin,SuperAdmin")]
    public async Task<IActionResult> UpdateQueue(
        int stationId,
        [FromBody] UpdateQueueDto dto)
    {
        await _stationService.UpdateQueueAsync(stationId, dto);

        return Ok(new
        {
            message = "Navbat ma'lumoti yangilandi."
        });
    }

    /// <summary>
    /// Station ichidagi ko'p fuel ma'lumotlarini birdaniga update qilish
    /// Operator, Admin, SuperAdmin
    /// </summary>
    [HttpPut("{stationId:int}/fuel")]
    [Authorize(Roles = "Operator,Admin,SuperAdmin")]
    public async Task<IActionResult> UpdateFuel(
        int stationId,
        [FromBody] UpdateStationFuelDto dto)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(currentUserId))
        {
            return Unauthorized(new
            {
                message = "Foydalanuvchi aniqlanmadi."
            });
        }

        await _stationService.UpdateStationFuelAsync(stationId, dto, currentUserId);

        return Ok(new
        {
            message = "Fuel ma'lumotlari yangilandi."
        });
    }

    /// <summary>
    /// Eng yaqin stationlar
    /// Public endpoint
    /// </summary>
    [HttpGet("nearest")]
    [AllowAnonymous]
    public async Task<IActionResult> GetNearest(
        [FromQuery] double latitude,
        [FromQuery] double longitude,
        [FromQuery] int take = 10)
    {
        var result = await _stationService.GetNearestStationsAsync(
            latitude,
            longitude,
            take);

        return Ok(result);
    }

    /// <summary>
    /// Ranking bo'yicha stationlar
    /// Public endpoint
    /// </summary>
    [HttpGet("ranked")]
    [AllowAnonymous]
    public async Task<IActionResult> GetRanked([FromQuery] RankedStationsFilterDto filter)
    {
        var result = await _stationService.GetRankedStationsAsync(filter);
        return Ok(result);
    }
}