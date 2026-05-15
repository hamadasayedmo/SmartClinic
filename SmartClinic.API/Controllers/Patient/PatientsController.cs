using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.API.Controllers.Base;
using SmartClinic.Application.Common.Responses;
using SmartClinic.Application.DTOs.Patient;
using SmartClinic.Application.Interfaces.Services.Patient;
using SmartClinic.Domain.Enums;
using System.Security.Claims;

namespace SmartClinic.API.Controllers.Patient;

[ApiController]
[Route("api/[controller]")]
public class PatientsController
    : BaseController<
        PatientResponseDto,
        CreatePatientDto,
        UpdatePatientDto,
        int>
{
    private readonly IPatientService _patientService;

    public PatientsController(IPatientService service)
        : base(service)
    {
        _patientService = service;
    }

    // GET ALL PATIENTS
    [Authorize(Roles =
        $"{nameof(UserRole.Admin)}," +
        $"{nameof(UserRole.Doctor)}," +
        $"{nameof(UserRole.Receptionist)}")]
    public override async Task<IActionResult> GetAll()
        => await base.GetAll();

    // SEARCH PATIENTS
    [Authorize(Roles =
        $"{nameof(UserRole.Admin)}," +
        $"{nameof(UserRole.Doctor)}," +
        $"{nameof(UserRole.Receptionist)}")]
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] PatientSearchDto dto)
    {
        var result = await _patientService.SearchAsync(dto);

        var list = result?.ToList() ?? new List<PatientResponseDto>();

        return Ok(new ApiResponse<IEnumerable<PatientResponseDto>>
        {
            Success = true,
            Message = list.Any()
                ? "Patients retrieved successfully"
                : "No patients found",
            Data = list
        });
    }

    // GET BY ID (Patient Profile)
    [Authorize(Roles =
        $"{nameof(UserRole.Admin)}," +
        $"{nameof(UserRole.Doctor)}," +
        $"{nameof(UserRole.Receptionist)}")]
    public override async Task<IActionResult> GetById(int id)
        => await base.GetById(id);


    [Authorize(Roles = nameof(UserRole.Patient))]
    [HttpGet("me")]
    public async Task<IActionResult> GetMyProfile()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var result = await _patientService.GetByUserIdAsync(userId);

        return Ok(result);
    }

    // CREATE PATIENT
    [Authorize(Roles =
        $"{nameof(UserRole.Admin)}," +
        $"{nameof(UserRole.Receptionist)}")]
    public override async Task<IActionResult> Create(CreatePatientDto dto)
        => await base.Create(dto);

    // UPDATE PATIENT
    [Authorize(Roles =
        $"{nameof(UserRole.Admin)}," +
        $"{nameof(UserRole.Receptionist)}")]
    public override async Task<IActionResult> Update(int id, UpdatePatientDto dto)
        => await base.Update(id, dto);

    // DELETE (Soft Delete)
    [Authorize(Roles = nameof(UserRole.Admin))]
    public override async Task<IActionResult> Delete(int id)
        => await base.Delete(id);
}