using FluentValidation;
using SmartClinic.Application.DTOs.Doctor;

namespace SmartClinic.Application.Validators.Doctor;

public class UpdateDoctorValidator : AbstractValidator<UpdateDoctorDto>
{
    public UpdateDoctorValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(100).WithMessage("Name must not exceed 100 characters");

        RuleFor(x => x.Specialization)
            .NotEmpty().WithMessage("Specialization is required")
            .MaximumLength(150).WithMessage("Specialization must not exceed 150 characters");
    }
}