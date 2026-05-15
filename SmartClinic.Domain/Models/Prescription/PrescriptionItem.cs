using SmartClinic.Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartClinic.Domain.Models
{
    public class PrescriptionItem : BaseModel
    {
        public int PrescriptionId { get; set; }
        public Prescriptions Prescription { get; set; } = null!;

        public string MedicineName { get; set; } = string.Empty;

        public string? Dosage { get; set; }

        public string? Frequency { get; set; }

        public string? Instructions { get; set; }
    }
}
