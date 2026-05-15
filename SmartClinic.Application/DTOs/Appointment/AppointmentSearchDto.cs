using SmartClinic.Domain.Enums;

namespace SmartClinic.Application.DTOs.Appointment;

public class AppointmentSearchDto
{
    public int? DoctorId { get; set; }

    public int? PatientId { get; set; }

    public DateTime? Date { get; set; }

    public AppointmentStatus? Status { get; set; }
}