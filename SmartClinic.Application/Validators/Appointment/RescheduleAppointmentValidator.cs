using FluentValidation;
using SmartClinic.Application.DTOs.Appointment;

public class RescheduleAppointmentValidator
    : AbstractValidator<RescheduleAppointmentDto>
{
    public RescheduleAppointmentValidator()
    {
        RuleFor(x => x.StartTime)
            .Must(BeValidSlot)
            .WithMessage("Appointments must be in 30-minute slots (e.g. 10:00, 10:30, 11:00)");

        RuleFor(x => x.StartTime)
            .GreaterThan(DateTime.UtcNow)
            .WithMessage("Appointment must be in the future");
    }

    private bool BeValidSlot(DateTime time)
    {
        return time.Second == 0 &&
               (time.Minute % 30 == 0);
    }
}