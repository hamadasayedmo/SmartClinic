using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SmartClinic.Application.Common.Exceptions;
using SmartClinic.Application.DTOs.Appointment;
using SmartClinic.Application.Interfaces.Repositories;
using SmartClinic.Application.Interfaces.Services.Appointment;
using SmartClinic.Application.Services.Base;
using SmartClinic.Domain.Enums;
using SmartClinic.Domain.Models;

using PatientModel = SmartClinic.Domain.Models.Patient;
using AppointmentModel = SmartClinic.Domain.Models.Appointment;

namespace SmartClinic.Application.Services.Appointment;

public class AppointmentService : BaseService<
    AppointmentModel,
    AppointmentResponseDto,
    CreateAppointmentDto,
    UpdateAppointmentDto,
    int>,
    IAppointmentService
{
    private readonly IGenericRepository<Doctor, int> _doctorRepository;
    private readonly IGenericRepository<PatientModel, int> _patientRepository;

    private const int AppointmentDurationMinutes = 30;

    public AppointmentService(
        IUnitOfWork unitOfWork,
        IGenericRepository<AppointmentModel, int> repository,
        IGenericRepository<Doctor, int> doctorRepository,
        IGenericRepository<PatientModel, int> patientRepository,
        IMapper mapper)
        : base(unitOfWork, repository, mapper)
    {
        _doctorRepository = doctorRepository;
        _patientRepository = patientRepository;
    }

    // ================= CREATE =================
    public override async Task<AppointmentResponseDto> AddAsync(CreateAppointmentDto dto)
    {
        if (dto.StartTime <= DateTime.UtcNow)
            throw new BusinessException("Appointment must be in the future");

        // ✔ FIX CS0201 (important)
        var doctor = await _doctorRepository.GetByIdAsync(dto.DoctorId)
            ?? throw new BusinessException("Doctor not found");

        var patient = await _patientRepository.GetByIdAsync(dto.PatientId)
            ?? throw new BusinessException("Patient not found");

        var start = dto.StartTime;
        var end = start.AddMinutes(AppointmentDurationMinutes);

        var query = await _repository.QueryAsync();

        var doctorOverlap = await query.AnyAsync(x =>
            x.DoctorId == dto.DoctorId &&
            !x.IsDeleted &&
            x.Status != AppointmentStatus.Cancelled &&
            start < x.StartTime.AddMinutes(AppointmentDurationMinutes) &&
            x.StartTime < end);

        if (doctorOverlap)
            throw new BusinessException("Doctor is not available in this time slot");

        var patientDaily = await query.AnyAsync(x =>
            x.PatientId == dto.PatientId &&
            !x.IsDeleted &&
            x.Status != AppointmentStatus.Cancelled &&
            x.StartTime.Date == start.Date);

        if (patientDaily)
            throw new BusinessException("Patient already has an appointment today");

        var entity = new AppointmentModel
        {
            PatientId = dto.PatientId,
            DoctorId = dto.DoctorId,
            StartTime = start,
            EndTime = end,
            Status = AppointmentStatus.Scheduled,
            Reason = dto.Reason,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow,
            Notes = dto.Notes
        };

        await _repository.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<AppointmentResponseDto>(entity);
    }

    // ================= CANCEL =================
    public async Task CancelAsync(int id)
    {
        var appointment = await _repository.GetByIdAsync(id)
            ?? throw new BusinessException("Appointment not found");

        EnsureNotFinalState(appointment);

        appointment.Status = AppointmentStatus.Cancelled;
        appointment.UpdatedAt = DateTime.UtcNow;

        _repository.Update(appointment);
        await _unitOfWork.SaveChangesAsync();
    }

    // ================= RESCHEDULE =================
    public async Task RescheduleAsync(int id, RescheduleAppointmentDto dto)
    {
        var appointment = await _repository.GetByIdAsync(id)
            ?? throw new BusinessException("Appointment not found");

        EnsureNotFinalState(appointment);

        var start = dto.StartTime;
        var end = start.AddMinutes(AppointmentDurationMinutes);

        var query = await _repository.QueryAsync();

        var overlap = await query.AnyAsync(x =>
            x.Id != appointment.Id &&
            x.DoctorId == appointment.DoctorId &&
            !x.IsDeleted &&
            x.Status != AppointmentStatus.Cancelled &&
            start < x.StartTime.AddMinutes(AppointmentDurationMinutes) &&
            x.StartTime < end);

        if (overlap)
            throw new BusinessException("Doctor is not available in this time slot");

        appointment.StartTime = start;
        appointment.EndTime = end;
        appointment.UpdatedAt = DateTime.UtcNow;

        _repository.Update(appointment);
        await _unitOfWork.SaveChangesAsync();
    }

    // ================= UPDATE STATUS =================
    public async Task UpdateStatusAsync(int id, UpdateAppointmentStatusDto dto)
    {
        var appointment = await _repository.GetByIdAsync(id)
            ?? throw new BusinessException("Appointment not found");

        EnsureValidStatusTransition(appointment.Status, dto.Status);

        appointment.Status = dto.Status;
        appointment.UpdatedAt = DateTime.UtcNow;

        _repository.Update(appointment);
        await _unitOfWork.SaveChangesAsync();
    }

    // ================= SEARCH =================
    public async Task<IEnumerable<AppointmentResponseDto>> SearchAsync(AppointmentSearchDto dto)
    {
        var query = await _repository.QueryAsync();

        var result = await query
            .Include(x => x.Doctor)
            .Include(x => x.Patient)
            .Where(x =>
                !x.IsDeleted &&
                (!dto.DoctorId.HasValue || x.DoctorId == dto.DoctorId) &&
                (!dto.PatientId.HasValue || x.PatientId == dto.PatientId) &&
                (!dto.Date.HasValue || x.StartTime.Date == dto.Date.Value.Date) &&
                (!dto.Status.HasValue || x.Status == dto.Status))
            .OrderByDescending(x => x.StartTime)
            .ToListAsync();

        return _mapper.Map<IEnumerable<AppointmentResponseDto>>(result);
    }

    // ================= DOCTOR SCHEDULE =================
    public async Task<IEnumerable<AppointmentResponseDto>> GetDoctorScheduleAsync(int doctorId)
    {
        var doctor = await _doctorRepository.GetByIdAsync(doctorId)
            ?? throw new BusinessException("Doctor not found");

        var query = await _repository.QueryAsync();

        var result = await query
            .Include(x => x.Patient)
            .Where(x =>
                x.DoctorId == doctorId &&
                !x.IsDeleted &&
                x.Status != AppointmentStatus.Cancelled)
            .OrderBy(x => x.StartTime)
            .ToListAsync();

        return _mapper.Map<IEnumerable<AppointmentResponseDto>>(result);
    }

    // ================= PATIENT =================
    public async Task<IEnumerable<AppointmentResponseDto>> GetPatientAppointmentsAsync(int patientId)
    {
        var patient = await _patientRepository.GetByIdAsync(patientId)
            ?? throw new BusinessException("Patient not found");

        var query = await _repository.QueryAsync();

        var result = await query
            .Include(x => x.Doctor)
            .Include(x => x.Patient)
            .Where(x =>
                x.PatientId == patientId &&
                !x.IsDeleted &&
                x.Status != AppointmentStatus.Cancelled)
            .OrderByDescending(x => x.StartTime)
            .ToListAsync();

        return _mapper.Map<IEnumerable<AppointmentResponseDto>>(result);
    }

    // ================= HELPERS =================
    private static void EnsureNotFinalState(AppointmentModel appointment)
    {
        if (appointment.Status == AppointmentStatus.Cancelled)
            throw new BusinessException("Cancelled appointment cannot be modified");

        if (appointment.Status == AppointmentStatus.Completed)
            throw new BusinessException("Completed appointment is final state");
    }

    private static void EnsureValidStatusTransition(AppointmentStatus current, AppointmentStatus next)
    {
        if (current == AppointmentStatus.Cancelled)
            throw new BusinessException("Cancelled appointment cannot be modified");

        if (current == AppointmentStatus.Completed)
            throw new BusinessException("Completed appointment is final state");

        if (current == next)
            throw new BusinessException("Already in this status");
    }
}