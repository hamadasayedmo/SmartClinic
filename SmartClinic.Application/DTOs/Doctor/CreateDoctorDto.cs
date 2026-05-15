namespace SmartClinic.Application.DTOs.Doctor;

public class CreateDoctorDto
{
    public string Name { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public int UserId { get; set; }
}