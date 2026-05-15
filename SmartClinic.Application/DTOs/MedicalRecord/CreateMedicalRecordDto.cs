namespace SmartClinic.Application.DTOs.MedicalRecord;

public class CreateMedicalRecordDto
{
    public int AppointmentId { get; set; }
    public string Diagnosis { get; set; } = string.Empty;
    public string? Notes { get; set; }
}