using SmartClinic.Domain.Enums;
using SmartClinic.Domain.Models.Base;

namespace SmartClinic.Domain.Models;

public class Patient : BaseModel
{
    public string Name { get; set; } = null!;
    public string? Phone { get; set; }
    public Gender Gender { get; set; }
    public DateTime? DateOfBirth { get; set; }

    public bool IsDeleted { get; set; } = false;

    public int UserId { get; set; }
    public User User { get; set; } = null!;


    // Navigation
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();
}