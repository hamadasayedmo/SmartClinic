using SmartClinic.Domain.Enums;

namespace SmartClinic.Application.DTOs.Patient;

public class PatientResponseDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public Gender Gender { get; set; }

    public DateTime DateOfBirth { get; set; }
}