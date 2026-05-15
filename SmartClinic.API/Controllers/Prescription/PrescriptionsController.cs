using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Application.DTOs.Prescription;
using SmartClinic.Application.Interfaces.Services.Prescription;
using SmartClinic.Domain.Enums;

namespace SmartClinic.API.Controllers;

[ApiController]
[Route("api/medical-records")]
public class PrescriptionsController : ControllerBase
{
    private readonly IPrescriptionService _service;

    public PrescriptionsController(IPrescriptionService service)
    {
        _service = service;
    }

    // =========================================================
    // CREATE PRESCRIPTION (Doctor Only)
    // =========================================================
    [Authorize(Roles = nameof(UserRole.Doctor))]
    [HttpPost("prescriptions")]
    public async Task<IActionResult> Create(CreatePrescriptionDto dto)
    {
        var result = await _service.CreateAsync(dto);

        return result.Success ? Ok(result) : BadRequest(result);
    }

    // =========================================================
    // UPDATE PRESCRIPTION (Doctor Only)
    // =========================================================
    [Authorize(Roles = nameof(UserRole.Doctor))]
    [HttpPut("prescriptions/{id}")]
    public async Task<IActionResult> Update(int id, UpdatePrescriptionDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);

        return result.Success ? Ok(result) : BadRequest(result);
    }

    // =========================================================
    // GET BY ID (Doctor / Admin / Receptionist)
    // =========================================================
    [Authorize(Roles =
        $"{nameof(UserRole.Doctor)}," +
        $"{nameof(UserRole.Admin)}," +
        $"{nameof(UserRole.Receptionist)}")]
    [HttpGet("prescriptions/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);

        return result.Success ? Ok(result) : NotFound(result);
    }

    // =========================================================
    // GET BY MEDICAL RECORD (Doctor / Admin)
    // =========================================================
    [Authorize(Roles =
        $"{nameof(UserRole.Doctor)}," +
        $"{nameof(UserRole.Admin)}")]
    [HttpGet("{medicalRecordId}/prescriptions")]
    public async Task<IActionResult> GetByMedicalRecord(int medicalRecordId)
    {
        var result = await _service.GetByMedicalRecordIdAsync(medicalRecordId);

        return Ok(result);
    }
}