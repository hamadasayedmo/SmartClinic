using SmartClinic.Application.Common.Responses;
using SmartClinic.Application.DTOs.Doctor;
using SmartClinic.Application.Interfaces.Services;
using SmartClinic.Application.Interfaces.Services.Base;

namespace SmartClinic.Application.Interfaces.Services.Doctor;

public interface IDoctorService
    : IBaseService<DoctorResponseDto, CreateDoctorDto, UpdateDoctorDto, int>
{
    // ✅ DoctorSearchDto مش PatientSearchDto
    Task<IEnumerable<DoctorResponseDto>> SearchAsync(DoctorSearchDto dto);
}