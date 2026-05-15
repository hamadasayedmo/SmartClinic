using SmartClinic.Domain.Models.Base;

namespace SmartClinic.Domain.Models;

public class MedicalRecord : BaseModel
{
    public int PatientId { get; set; }
    public Patient Patient { get; set; } = null!;

    public int DoctorId { get; set; }
    public Doctor Doctor { get; set; } = null!;

    public int? AppointmentId { get; set; }
    public Appointment? Appointment { get; set; }

    public string? Diagnosis { get; set; }
    public string? Notes { get; set; }

    public DateTime? UpdatedAt { get; set; }

    // Navigation (1:n)
    public ICollection<Prescriptions> Prescriptions { get; set; } = new List<Prescriptions>();
}