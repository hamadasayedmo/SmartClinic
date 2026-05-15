using SmartClinic.Domain.Enums;
using SmartClinic.Domain.Models.Base;

namespace SmartClinic.Domain.Models;

public class Appointment : BaseModel
{
    // ==============================
    // Relations
    // ==============================
    public int PatientId { get; set; }

    public Patient Patient { get; set; } = null!;

    public int DoctorId { get; set; }

    public Doctor Doctor { get; set; } = null!;


    // ==============================
    // Scheduling
    // ==============================
    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }


    // ==============================
    // Appointment Status
    // ==============================
    public AppointmentStatus Status { get; set; }


    // ==============================
    // Medical Details
    // ==============================
    public string? Reason { get; set; }

    public string? Notes { get; set; }


    // ==============================
    // Tracking
    // ==============================
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public bool IsDeleted { get; set; } = false;
}