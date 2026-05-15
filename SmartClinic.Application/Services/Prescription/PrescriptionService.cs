using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SmartClinic.Application.Common.Responses;
using SmartClinic.Application.DTOs.Prescription;
using SmartClinic.Application.Interfaces.Repositories;
using SmartClinic.Application.Interfaces.Services.Prescription;
using SmartClinic.Domain.Enums;
using SmartClinic.Domain.Models;

namespace SmartClinic.Application.Services.Prescription;

public class PrescriptionService : IPrescriptionService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public PrescriptionService(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    // =========================================================
    // Create Prescription
    // =========================================================
    public async Task<ApiResponse<PrescriptionResponseDto>>
        CreateAsync(CreatePrescriptionDto dto)
    {
        var medicalRecord = await _unitOfWork.MedicalRecords
            .GetByIdAsync(dto.MedicalRecordId);

        if (medicalRecord == null)
        {
            return new ApiResponse<PrescriptionResponseDto>
            {
                Success = false,
                Message = "Medical record not found",
                Data = null
            };
        }

        var prescription = new Prescriptions
        {
            MedicalRecordId = dto.MedicalRecordId,

            // Default Status
            Status = PrescriptionStatus.Draft,

            Items = dto.Items.Select(x => new PrescriptionItem
            {
                MedicineName = x.MedicineName,
                Dosage = x.Dosage,
                Frequency = x.Frequency,
                Instructions = x.Instructions
            }).ToList()
        };

        await _unitOfWork.Prescriptions.AddAsync(prescription);

        await _unitOfWork.SaveChangesAsync();

        return new ApiResponse<PrescriptionResponseDto>
        {
            Success = true,
            Message = "Prescription created successfully",
            Data = _mapper.Map<PrescriptionResponseDto>(prescription)
        };
    }

    // =========================================================
    // Update Prescription
    // =========================================================
    public async Task<ApiResponse<PrescriptionResponseDto>>
        UpdateAsync(int id, UpdatePrescriptionDto dto)
    {
        var query = await _unitOfWork.Prescriptions.QueryAsync();

        var entity = await query
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (entity == null)
        {
            return new ApiResponse<PrescriptionResponseDto>
            {
                Success = false,
                Message = "Prescription not found",
                Data = null
            };
        }

        // Prevent update after confirmation
        if (entity.Status == PrescriptionStatus.Confirmed)
        {
            return new ApiResponse<PrescriptionResponseDto>
            {
                Success = false,
                Message = "Cannot update confirmed prescription",
                Data = null
            };
        }

        // Replace old items
        entity.Items.Clear();

        foreach (var item in dto.Items)
        {
            entity.Items.Add(new PrescriptionItem
            {
                MedicineName = item.MedicineName,
                Dosage = item.Dosage,
                Frequency = item.Frequency,
                Instructions = item.Instructions
            });
        }

        // Update Status
        if (dto.Status.HasValue)
        {
            entity.Status = dto.Status.Value;
        }

        _unitOfWork.Prescriptions.Update(entity);

        await _unitOfWork.SaveChangesAsync();

        return new ApiResponse<PrescriptionResponseDto>
        {
            Success = true,
            Message = "Prescription updated successfully",
            Data = _mapper.Map<PrescriptionResponseDto>(entity)
        };
    }

    // =========================================================
    // Get By MedicalRecordId
    // =========================================================
    public async Task<ApiResponse<IEnumerable<PrescriptionResponseDto>>>
    GetByMedicalRecordIdAsync(int medicalRecordId)
    {
        var data = await _unitOfWork.Prescriptions.QueryAsync();

        var prescriptions = await data
            .Include(x => x.Items)
            .Where(x => x.MedicalRecordId == medicalRecordId)
            .ToListAsync();

        if (!prescriptions.Any())
        {
            return new ApiResponse<IEnumerable<PrescriptionResponseDto>>
            {
                Success = true,
                Message = "No prescriptions found for this medical record",
                Data = Enumerable.Empty<PrescriptionResponseDto>()
            };
        }

        return new ApiResponse<IEnumerable<PrescriptionResponseDto>>
        {
            Success = true,
            Message = "Data retrieved successfully",
            Data = _mapper.Map<IEnumerable<PrescriptionResponseDto>>(prescriptions)
        };
    }

    // =========================================================
    // Get By Id
    // =========================================================
    public async Task<ApiResponse<PrescriptionResponseDto>>
        GetByIdAsync(int id)
    {
        var query = await _unitOfWork.Prescriptions.QueryAsync();

        var prescription = await query
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (prescription == null)
        {
            return new ApiResponse<PrescriptionResponseDto>
            {
                Success = false,
                Message = "Prescription not found",
                Data = null
            };
        }

        return new ApiResponse<PrescriptionResponseDto>
        {
            Success = true,
            Message = "Prescription retrieved successfully",
            Data = _mapper.Map<PrescriptionResponseDto>(prescription)
        };
    }
}