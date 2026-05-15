using SmartClinic.Domain.Enums;
using SmartClinic.Domain.Models;
using SmartClinic.Domain.Models.Base;

public class Prescriptions : BaseModel
{
    public int MedicalRecordId { get; set; }
    public MedicalRecord MedicalRecord { get; set; } = null!;

    public PrescriptionStatus Status { get; set; }

    public ICollection<PrescriptionItem> Items { get; set; }
        = new List<PrescriptionItem>();
}