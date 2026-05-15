using Microsoft.AspNetCore.Http;

namespace SmartClinic.Application.Common.Authorization;

public static class AuthorizationResourceResolver
{
    public static string GetResource(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLower() ?? "";

        if (path.Contains("/medical-records"))
            return AuthorizationResources.MedicalRecord;

        if (path.Contains("/appointments"))
        {
            if (path.Contains("/patient/"))
                return "patient appointments";

            if (path.Contains("/doctor/"))
                return "doctor schedule";

            return AuthorizationResources.Appointment;
        }

        if (path.Contains("/patients"))
            return AuthorizationResources.Patient;

        if (path.Contains("/doctors"))
            return AuthorizationResources.Doctor;

        return "resource";
    }
}