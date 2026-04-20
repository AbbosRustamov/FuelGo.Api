namespace FuelGo.Api.Domain.Constants;

public static class Policies
{
    public const string SuperAdminOnly = "SuperAdminOnly";
    public const string AdminOrSuperAdmin = "AdminOrSuperAdmin";
    public const string OperatorOrAdmin = "OperatorOrAdmin";
    public const string CanManageOwnStation = "CanManageOwnStation";
}