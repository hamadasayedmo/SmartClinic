using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Application.DTOs.MedicalRecord;
using SmartClinic.Application.Interfaces.Services.MedicalRecord;
using SmartClinic.Domain.Enums;

namespace SmartClinic.API.Controllers;

[ApiController]
[Route("api/medical-records")]
public class MedicalRecordsController : ControllerBase
{
    private readonly IMedicalRecordService _service;

    public MedicalRecordsController(IMedicalRecordService service)
    {
        _service = service;
    }

    // ================= CREATE =================
    [Authorize(Roles = nameof(UserRole.Doctor))]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMedicalRecordDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _service.CreateMedicalRecordAsync(dto);

        return result.Success ? Ok(result) : BadRequest(result);
    }

    // ================= UPDATE =================
    [Authorize(Roles = nameof(UserRole.Doctor))]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateMedicalRecordDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _service.UpdateMedicalRecordAsync(id, dto);

        return result.Success ? Ok(result) : BadRequest(result);
    }

    // ================= PATIENT HISTORY =================
    [Authorize(Roles =
        $"{nameof(UserRole.Doctor)}," +
        $"{nameof(UserRole.Admin)}")]
    [HttpGet("patient/{patientId}")]
    public async Task<IActionResult> GetPatientHistory(
        int patientId,
        int page = 1,
        int pageSize = 10)
    {
        var result = await _service.GetPatientRecordsAsync(patientId, page, pageSize);

        return Ok(result);
    }
}