using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Application.Common.Responses;
using SmartClinic.Application.DTOs.Appointment;
using SmartClinic.Application.Interfaces.Services.Appointment;
using SmartClinic.Domain.Enums;
using System.Security.Claims;

namespace SmartClinic.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _service;

    public AppointmentsController(IAppointmentService service)
    {
        _service = service;
    }

    // ================= CREATE =================
    [Authorize(Roles =
        $"{nameof(UserRole.Admin)}," +
        $"{nameof(UserRole.Receptionist)}")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateAppointmentDto dto)
    {
        var result = await _service.AddAsync(dto);

        return Ok(new ApiResponse<AppointmentResponseDto>
        {
            Success = true,
            Message = "Appointment created successfully",
            Data = result
        });
    }

    // ================= SEARCH =================
    [Authorize(Roles =
        $"{nameof(UserRole.Admin)}," +
        $"{nameof(UserRole.Receptionist)}")]
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] AppointmentSearchDto dto)
    {
        var result = await _service.SearchAsync(dto);

        return Ok(new ApiResponse<IEnumerable<AppointmentResponseDto>>
        {
            Success = true,
            Message = "Appointments retrieved successfully",
            Data = result
        });
    }

    // ================= CANCEL =================
    [Authorize(Roles =
        $"{nameof(UserRole.Admin)}," +
        $"{nameof(UserRole.Receptionist)}")]
    [HttpPatch("{id}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        await _service.CancelAsync(id);

        return Ok(new ApiResponse<string>
        {
            Success = true,
            Message = "Appointment cancelled successfully"
        });
    }

    // ================= RESCHEDULE =================
    [Authorize(Roles =
        $"{nameof(UserRole.Admin)}," +
        $"{nameof(UserRole.Receptionist)}")]
    [HttpPatch("{id}/reschedule")]
    public async Task<IActionResult> Reschedule(int id, RescheduleAppointmentDto dto)
    {
        await _service.RescheduleAsync(id, dto);

        return Ok(new ApiResponse<string>
        {
            Success = true,
            Message = "Appointment rescheduled successfully"
        });
    }

    // ================= UPDATE STATUS =================
    [Authorize(Roles =
        $"{nameof(UserRole.Admin)}," +
        $"{nameof(UserRole.Doctor)}")]
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, UpdateAppointmentStatusDto dto)
    {
        await _service.UpdateStatusAsync(id, dto);

        return Ok(new ApiResponse<string>
        {
            Success = true,
            Message = "Appointment status updated successfully"
        });
    }

    // ================= DOCTOR SCHEDULE =================
    [Authorize(Roles =
        $"{nameof(UserRole.Admin)}," +
        $"{nameof(UserRole.Doctor)}")]
    [HttpGet("doctor/{doctorId}/schedule")]
    public async Task<IActionResult> DoctorSchedule(int doctorId)
    {
        var result = await _service.GetDoctorScheduleAsync(doctorId);

        return Ok(new ApiResponse<IEnumerable<AppointmentResponseDto>>
        {
            Success = true,
            Message = "Doctor schedule retrieved successfully",
            Data = result
        });
    }

    // ================= PATIENT APPOINTMENTS =================
    [Authorize(Roles =
    $"{nameof(UserRole.Admin)}," +
    $"{nameof(UserRole.Doctor)}," +
    $"{nameof(UserRole.Receptionist)}," +
    $"{nameof(UserRole.Patient)}")]
    [HttpGet("patient/{patientId}/appointments")]
    public async Task<IActionResult> PatientAppointments(int patientId)
    {
        var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        // 🔐 أهم حماية
        if (User.IsInRole(nameof(UserRole.Patient)) && patientId != currentUserId)
        {
            return Forbid();
        }

        var result = await _service.GetPatientAppointmentsAsync(patientId);

        return Ok(new ApiResponse<IEnumerable<AppointmentResponseDto>>
        {
            Success = true,
            Message = "Patient appointments retrieved successfully",
            Data = result
        });
    }
}