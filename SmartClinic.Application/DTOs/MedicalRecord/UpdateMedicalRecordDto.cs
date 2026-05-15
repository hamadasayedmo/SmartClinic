namespace SmartClinic.Application.DTOs.MedicalRecord;

public class UpdateMedicalRecordDto
{
    public string Diagnosis { get; set; } = string.Empty;
    public string? Notes { get; set; }
}