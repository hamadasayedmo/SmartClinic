using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.API.Controllers.Base;
using SmartClinic.Application.DTOs.Doctor;
using SmartClinic.Application.Interfaces.Services.Doctor;
using SmartClinic.Domain.Enums;

namespace SmartClinic.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DoctorsController
    : BaseController<DoctorResponseDto, CreateDoctorDto, UpdateDoctorDto, int>
{
    private readonly IDoctorService _doctorService;

    public DoctorsController(IDoctorService service) : base(service)
    {
        _doctorService = service;
    }

    // GET ALL
    [Authorize(Roles =
        $"{nameof(UserRole.Admin)}," +
        $"{nameof(UserRole.Doctor)}," +
        $"{nameof(UserRole.Receptionist)}")]
    [HttpGet]
    public override async Task<IActionResult> GetAll()
        => await base.GetAll();

    // SEARCH
    [Authorize(Roles =
        $"{nameof(UserRole.Admin)}," +
        $"{nameof(UserRole.Doctor)}," +
        $"{nameof(UserRole.Receptionist)}")]
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] DoctorSearchDto dto)
    {
        var result = await _doctorService.SearchAsync(dto);
        return Ok(result);
    }

    // GET BY ID
    [Authorize(Roles =
        $"{nameof(UserRole.Admin)}," +
        $"{nameof(UserRole.Doctor)}," +
        $"{nameof(UserRole.Receptionist)}")]
    [HttpGet("{id}")]
    public override async Task<IActionResult> GetById(int id)
        => await base.GetById(id);

    // CREATE
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpPost]
    public override async Task<IActionResult> Create(CreateDoctorDto dto)
        => await base.Create(dto);

    // UPDATE
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpPut("{id}")]
    public override async Task<IActionResult> Update(int id, UpdateDoctorDto dto)
        => await base.Update(id, dto);

    // DELETE
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpDelete("{id}")]
    public override async Task<IActionResult> Delete(int id)
        => await base.Delete(id);
}