using SmartClinic.Domain.Enums;

namespace SmartClinic.Application.DTOs.Appointment;

public class UpdateAppointmentDto
{
    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public AppointmentStatus Status { get; set; }

    public string? Reason { get; set; }

    public string? Notes { get; set; }
}