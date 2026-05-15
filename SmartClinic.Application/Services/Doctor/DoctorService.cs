using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SmartClinic.Application.Common.Exceptions;
using SmartClinic.Application.Common.Responses;
using SmartClinic.Application.DTOs.Doctor;
using SmartClinic.Application.Interfaces.Repositories;
using SmartClinic.Application.Interfaces.Services.Doctor;
using SmartClinic.Application.Services.Base;
using SmartClinic.Domain.Models;

namespace SmartClinic.Application.Services;

public class DoctorService
    : BaseService<
        Doctor,
        DoctorResponseDto,
        CreateDoctorDto,
        UpdateDoctorDto,
        int>,
      IDoctorService
{
    private readonly IUnitOfWork _unitOfWork;

    private readonly IGenericRepository<User, int> _userRepository;

    public DoctorService(
        IUnitOfWork unitOfWork,
        IGenericRepository<Doctor, int> repository,
        IGenericRepository<User, int> userRepository,
        IMapper mapper)
        : base(unitOfWork, repository, mapper)
    {
        _unitOfWork = unitOfWork;
        _userRepository = userRepository;
    }

    public override async Task<DoctorResponseDto> AddAsync(CreateDoctorDto dto)
    {
        // Check if user exists
        var user = await _userRepository.GetByIdAsync(dto.UserId);

        if (user == null)
            throw new BusinessException("User not found");

        // Check if user already assigned to another doctor
        var doctors = await _repository.GetAllAsync();

        var existingDoctor = doctors
            .FirstOrDefault(x => x.UserId == dto.UserId);

        if (existingDoctor != null)
            throw new BusinessException("This user is already assigned to another doctor");

        return await base.AddAsync(dto);
    }

    // Search by name or specialization
    public async Task<IEnumerable<DoctorResponseDto>> SearchAsync(DoctorSearchDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name) &&
            string.IsNullOrWhiteSpace(dto.Specialization))
        {
            throw new BusinessException(
                "Please provide Name or Specialization for search");
        }

        var query = await _repository.QueryAsync();

        var result = await query
            .Where(x =>
                (string.IsNullOrWhiteSpace(dto.Name) ||
                 x.Name.Contains(dto.Name)) &&

                (string.IsNullOrWhiteSpace(dto.Specialization) ||
                 x.Specialization.Contains(dto.Specialization)))
            .OrderBy(x => x.Name)
            .ToListAsync();

        return _mapper.Map<IEnumerable<DoctorResponseDto>>(result);
    }
}