using Microsoft.AspNetCore.Http;

namespace SmartClinic.Application.Common.Authorization;

public static class AuthorizationActionResolver
{
    public static string GetAction(HttpContext context)
    {
        return context.Request.Method switch
        {
            "GET" => AuthorizationActions.View,
            "POST" => AuthorizationActions.Create,
            "PUT" => AuthorizationActions.Update,
            "DELETE" => AuthorizationActions.Delete,
            _ => "unknown"
        };
    }
}