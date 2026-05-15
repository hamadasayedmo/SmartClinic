namespace SmartClinic.Application.DTOs.Appointment;

public class CreateAppointmentDto
{
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public DateTime StartTime { get; set; }
    public string? Reason { get; set; }
    public string? Notes { get; set; }
}