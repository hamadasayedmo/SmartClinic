using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SmartClinic.Application.Common.Exceptions;
using SmartClinic.Application.Common.Responses;
using SmartClinic.Application.DTOs.Patient;
using SmartClinic.Application.Interfaces.Repositories;
using SmartClinic.Application.Interfaces.Services.Patient;
using SmartClinic.Application.Services.Base;
using PatientModel = SmartClinic.Domain.Models.Patient;

namespace SmartClinic.Application.Services.Patient;

public class PatientService
    : BaseService<
        PatientModel,
        PatientResponseDto,
        CreatePatientDto,
        UpdatePatientDto,
        int>,
      IPatientService
{
    public PatientService(
        IUnitOfWork unitOfWork,
        IGenericRepository<PatientModel, int> repository,
        IMapper mapper)
        : base(unitOfWork, repository, mapper)
    {
    }

    // ==============================
    // Soft Delete
    // ==============================
    public override async Task<bool> DeleteAsync(int id)
    {
        var patient = await _repository.GetByIdAsync(id);

        if (patient == null)
            throw new BusinessException("Patient not found");

        patient.IsDeleted = true;

        _repository.Update(patient);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    // ==============================
    // Search Patients
    // ==============================
    public async Task<IEnumerable<PatientResponseDto>> SearchAsync(PatientSearchDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name) &&
            string.IsNullOrWhiteSpace(dto.Phone))
        {
            throw new BusinessException(
                "Please provide Name or Phone for search");
        }

        var patients = await _repository.GetAllAsync();

        var filtered = patients
            .Where(x =>
                !x.IsDeleted &&

                (
                    string.IsNullOrWhiteSpace(dto.Name) ||
                    x.Name.ToLower().Contains(dto.Name.ToLower())
                )

                &&

                (
                    string.IsNullOrWhiteSpace(dto.Phone) ||
                    x.Phone.Contains(dto.Phone)
                )
            )
            .OrderBy(x => x.Name)
            .ToList();

        return _mapper.Map<IEnumerable<PatientResponseDto>>(filtered);
    }


    public async Task<ApiResponse<PatientResponseDto>> GetByUserIdAsync(int userId)
    {
        var query = await _repository.QueryAsync();

        var entity = await query
            .FirstOrDefaultAsync(x => x.UserId == userId && !x.IsDeleted);

        if (entity == null)
        {
            return new ApiResponse<PatientResponseDto>
            {
                Success = false,
                Message = "Patient not found",
                Data = null
            };
        }

        return new ApiResponse<PatientResponseDto>
        {
            Success = true,
            Message = "Patient retrieved successfully",
            Data = _mapper.Map<PatientResponseDto>(entity)
        };
    }
}