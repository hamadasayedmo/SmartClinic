using FluentValidation;
using SmartClinic.Application.DTOs.Appointment;

namespace SmartClinic.Application.Validators.Appointment;

public class UpdateAppointmentValidator
    : AbstractValidator<UpdateAppointmentDto>
{
    public UpdateAppointmentValidator()
    {
        // =========================
        // Start Time
        // =========================
        RuleFor(x => x.StartTime)
            .GreaterThan(DateTime.UtcNow)
            .WithMessage("Appointment start time must be in the future");

        // =========================
        // End Time
        // =========================
        RuleFor(x => x.EndTime)
            .GreaterThan(x => x.StartTime)
            .WithMessage("End time must be greater than start time");

        // =========================
        // Reason
        // =========================
        RuleFor(x => x.Reason)
            .MaximumLength(500)
            .When(x => !string.IsNullOrWhiteSpace(x.Reason));

        // =========================
        // Notes (لو موجودة في DTO)
        // =========================
        RuleFor(x => x.Notes)
            .MaximumLength(1000)
            .When(x => !string.IsNullOrWhiteSpace(x.Notes));
    }
}