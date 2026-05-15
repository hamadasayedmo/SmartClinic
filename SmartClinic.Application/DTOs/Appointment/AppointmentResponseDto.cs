using SmartClinic.Domain.Enums;

namespace SmartClinic.Application.DTOs.Appointment;

public class AppointmentResponseDto
{
    public int Id { get; set; }

    public int PatientId { get; set; }

    public string PatientName { get; set; } = string.Empty;

    public int DoctorId { get; set; }

    public string DoctorName { get; set; } = string.Empty;

    public DateTime StartTime { get; set; }

    public DateTime EndTime => StartTime.AddMinutes(30);

    public AppointmentStatus Status { get; set; }

    public string? Reason { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }
}