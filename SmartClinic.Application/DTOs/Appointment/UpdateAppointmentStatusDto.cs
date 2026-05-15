using SmartClinic.Domain.Enums;

namespace SmartClinic.Application.DTOs.Appointment;

public class UpdateAppointmentStatusDto
{
    public AppointmentStatus Status { get; set; }
}