using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartClinic.Application.DTOs.Prescription
{
    public class CreatePrescriptionDto
    {
        public int MedicalRecordId { get; set; }

        public List<PrescriptionItemDto> Items { get; set; } = new();
    }
}
