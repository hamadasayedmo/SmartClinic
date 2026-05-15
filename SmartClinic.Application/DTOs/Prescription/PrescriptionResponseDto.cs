using SmartClinic.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartClinic.Application.DTOs.Prescription
{
    public class PrescriptionResponseDto
    {
        public int Id { get; set; }
        public int MedicalRecordId { get; set; }
        public PrescriptionStatus Status { get; set; } 

        public List<PrescriptionItemDto> Items { get; set; } = new();
    }
}
