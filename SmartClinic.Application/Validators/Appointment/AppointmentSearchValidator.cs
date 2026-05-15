using FluentValidation;
using SmartClinic.Application.DTOs.Appointment;

namespace SmartClinic.Application.Validators.Appointment;

public class AppointmentSearchValidator
    : AbstractValidator<AppointmentSearchDto>
{
    public AppointmentSearchValidator()
    {
        // لازم على الأقل فلتر واحد يكون موجود
        RuleFor(x => x)
            .Must(HasAtLeastOneFilter)
            .WithMessage("At least one search filter is required");

        // DoctorId validation
        RuleFor(x => x.DoctorId)
            .GreaterThan(0)
            .WithMessage("DoctorId must be greater than 0")
            .When(x => x.DoctorId.HasValue);

        // PatientId validation
        RuleFor(x => x.PatientId)
            .GreaterThan(0)
            .WithMessage("PatientId must be greater than 0")
            .When(x => x.PatientId.HasValue);

        // Status validation (لو Enum)
        RuleFor(x => x.Status)
            .IsInEnum()
            .WithMessage("Invalid appointment status")
            .When(x => x.Status.HasValue);

        // Date validation (اختياري تحسين)
        RuleFor(x => x.Date)
            .Must(BeValidDate)
            .WithMessage("Invalid date value")
            .When(x => x.Date.HasValue);
    }

    private static bool HasAtLeastOneFilter(AppointmentSearchDto x)
    {
        return x.DoctorId.HasValue ||
               x.PatientId.HasValue ||
               x.Date.HasValue ||
               x.Status.HasValue;
    }

    private static bool BeValidDate(DateTime? date)
    {
        if (!date.HasValue)
            return false;

        return date.Value > DateTime.MinValue;
    }
}