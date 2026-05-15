using SmartClinic.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace SmartClinic.Application.DTOs.Patient;

public class CreatePatientDto
{
    public string Name { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public Gender Gender { get; set; }

    public DateTime DateOfBirth { get; set; }
    public int UserId { get; set; }
}