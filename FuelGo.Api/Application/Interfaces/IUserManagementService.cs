using FuelGo.Api.Application.DTOs.Operators;

namespace FuelGo.Api.Application.Interfaces;

public interface IUserManagementService
{
    Task AssignOperatorToStationAsync(AssignOperatorDto dto);
}