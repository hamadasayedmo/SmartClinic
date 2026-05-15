using SmartClinic.Domain.Models.Base;


namespace SmartClinic.Domain.Models;

public class Doctor : BaseModel
{
    public string Name { get; set; } = null!;
    public string Specialization { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    // Navigation
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();
}