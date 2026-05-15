using SmartClinic.Application.Common.Responses;
using SmartClinic.Application.DTOs.MedicalRecord;
using SmartClinic.Application.Interfaces.Services.Base;

namespace SmartClinic.Application.Interfaces.Services.MedicalRecord;

public interface IMedicalRecordService
{
    Task<ApiResponse<MedicalRecordResponseDto>>
        CreateMedicalRecordAsync(CreateMedicalRecordDto dto);

    Task<ApiResponse<MedicalRecordResponseDto>>
        UpdateMedicalRecordAsync(int id, UpdateMedicalRecordDto dto);

    Task<ApiResponse<IEnumerable<MedicalRecordResponseDto>>>
        GetPatientRecordsAsync(int patientId, int page, int pageSize);
}