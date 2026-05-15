using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SmartClinic.Application.Common.Exceptions;
using SmartClinic.Application.Common.Responses;
using SmartClinic.Application.DTOs.MedicalRecord;
using SmartClinic.Application.Interfaces.Repositories;
using SmartClinic.Application.Interfaces.Services.MedicalRecord;
using SmartClinic.Domain.Enums;
using MedicalRecordModels = SmartClinic.Domain.Models.MedicalRecord;
using System.Security.Claims;

namespace SmartClinic.Application.Services.MedicalRecord;

public class MedicalRecordService : IMedicalRecordService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public MedicalRecordService(
        IUnitOfWork unitOfWork,
        IHttpContextAccessor httpContextAccessor)
    {
        _unitOfWork = unitOfWork;
        _httpContextAccessor = httpContextAccessor;
    }

    // =========================================================
    // CREATE
    // =========================================================
    public async Task<ApiResponse<MedicalRecordResponseDto>> CreateMedicalRecordAsync(CreateMedicalRecordDto dto)
    {
        var appointment = await _unitOfWork.Appointments.GetByIdAsync(dto.AppointmentId);

        if (appointment == null)
            return Fail<MedicalRecordResponseDto>("Appointment not found");

        if (appointment.Status != AppointmentStatus.Completed)
            return Fail<MedicalRecordResponseDto>("Medical record allowed only after completion");

        var existsQuery = await _unitOfWork.MedicalRecords.QueryAsync();

        if (await existsQuery.AnyAsync(x => x.AppointmentId == dto.AppointmentId))
            return Fail<MedicalRecordResponseDto>("Medical record already exists");

        var doctorId = GetCurrentUserId();

        var record = new MedicalRecordModels
        {
            AppointmentId = dto.AppointmentId,
            PatientId = appointment.PatientId,
            DoctorId = doctorId,
            Diagnosis = dto.Diagnosis,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.MedicalRecords.AddAsync(record);
        await _unitOfWork.SaveChangesAsync();

        return new ApiResponse<MedicalRecordResponseDto>
        {
            Success = true,
            Message = "Medical record created successfully",
            Data = Map(record)
        };
    }

    // =========================================================
    // UPDATE
    // =========================================================
    public async Task<ApiResponse<MedicalRecordResponseDto>> UpdateMedicalRecordAsync(int id, UpdateMedicalRecordDto dto)
    {
        var record = await _unitOfWork.MedicalRecords.GetByIdAsync(id);

        if (record == null)
            throw new KeyNotFoundException("Medical record not found");

        var doctorId = GetCurrentUserId();

        if (record.DoctorId != doctorId)
            throw new BusinessException("You are not allowed to update this record");

        record.Diagnosis = dto.Diagnosis;
        record.Notes = dto.Notes;
        record.UpdatedAt = DateTime.UtcNow;

        // EF Core tracks entity automatically → no UpdateAsync needed
        await _unitOfWork.SaveChangesAsync();

        return new ApiResponse<MedicalRecordResponseDto>
        {
            Success = true,
            Message = "Medical record updated successfully",
            Data = Map(record)
        };
    }

    // =========================================================
    // GET PATIENT HISTORY
    // =========================================================
    public async Task<ApiResponse<IEnumerable<MedicalRecordResponseDto>>> GetPatientRecordsAsync(
        int patientId,
        int page,
        int pageSize)
    {
        var query = await _unitOfWork.MedicalRecords.QueryAsync();

        var records = await query
            .Where(x => x.PatientId == patientId)
            .Include(x => x.Patient)
            .Include(x => x.Doctor)
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new ApiResponse<IEnumerable<MedicalRecordResponseDto>>
        {
            Success = true,
            Message = records.Any()
                ? "Medical records retrieved successfully"
                : "No medical records found",
            Data = records.Select(Map)
        };
    }

    // =========================================================
    // HELPERS
    // =========================================================
    private int GetCurrentUserId()
    {
        var value = _httpContextAccessor.HttpContext?
            .User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(value))
            throw new BusinessException("User not authenticated");

        return int.Parse(value);
    }

    private static MedicalRecordResponseDto Map(MedicalRecordModels record)
    {
        return new MedicalRecordResponseDto
        {
            Id = record.Id,
            PatientId = record.PatientId,
            DoctorId = record.DoctorId,
            Diagnosis = record.Diagnosis,
            Notes = record.Notes,
            CreatedAt = record.CreatedAt,
            UpdatedAt = record.UpdatedAt
        };
    }

    private static ApiResponse<T> Fail<T>(string message)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = message,
            Data = default
        };
    }
}