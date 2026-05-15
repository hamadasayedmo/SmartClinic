using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartClinic.Application.Common.Responses;
using SmartClinic.Application.DTOs.Prescription;

namespace SmartClinic.Application.Interfaces.Services.Prescription
{

    public interface IPrescriptionService
    {
        Task<ApiResponse<PrescriptionResponseDto>> CreateAsync(CreatePrescriptionDto dto);

        Task<ApiResponse<PrescriptionResponseDto>> UpdateAsync(int id, UpdatePrescriptionDto dto);

        Task<ApiResponse<PrescriptionResponseDto>> GetByIdAsync(int id);

        Task<ApiResponse<IEnumerable<PrescriptionResponseDto>>> GetByMedicalRecordIdAsync(int medicalRecordId);
    }
}
