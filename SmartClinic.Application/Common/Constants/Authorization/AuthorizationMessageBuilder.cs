using SmartClinic.Domain.Enums;

namespace SmartClinic.Application.Common.Authorization;

public static class AuthorizationMessageBuilder
{
    public static string Forbidden(UserRole role, string action, string resource)
    {
        return $"Role '{role}' is not allowed to {action} {resource}.";
    }

    public static string Unauthorized()
    {
        return "Unauthorized. Please login first.";
    }

    public static string AccessDenied()
    {
        return "Access denied.";
    }
}