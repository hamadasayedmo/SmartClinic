using SmartClinic.Application.Common.Responses;
using SmartClinic.Application.DTOs.Patient;
using SmartClinic.Application.Interfaces.Services.Base;

namespace SmartClinic.Application.Interfaces.Services.Patient;

public interface IPatientService
    : IBaseService<
        PatientResponseDto,
        CreatePatientDto,
        UpdatePatientDto,
        int>
{
    Task<ApiResponse<PatientResponseDto>> GetByUserIdAsync(int userId);
    Task<IEnumerable<PatientResponseDto>> SearchAsync(PatientSearchDto dto);
}