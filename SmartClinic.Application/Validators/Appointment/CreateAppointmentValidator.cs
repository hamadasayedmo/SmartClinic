using FluentValidation;
using SmartClinic.Application.DTOs.Appointment;

namespace SmartClinic.Application.Validators.Appointment;

public class CreateAppointmentValidator
    : AbstractValidator<CreateAppointmentDto>
{
    public CreateAppointmentValidator()
    {
        RuleFor(x => x.PatientId)
            .GreaterThan(0)
            .WithMessage("PatientId must be greater than 0");

        RuleFor(x => x.DoctorId)
            .GreaterThan(0)
            .WithMessage("DoctorId must be greater than 0");

        // =========================
        // Start Time
        // =========================
        RuleFor(x => x.StartTime)
            .GreaterThan(DateTime.UtcNow)
            .WithMessage("Appointment start time must be in the future");     

        // =========================
        // Reason
        // =========================
        RuleFor(x => x.Reason)
            .MaximumLength(500)
            .When(x => !string.IsNullOrWhiteSpace(x.Reason));
    }
}