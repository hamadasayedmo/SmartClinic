using FluentValidation;
using SmartClinic.Application.DTOs.Doctor;

namespace SmartClinic.Application.Validators.Doctor;

public class CreateDoctorValidator : AbstractValidator<CreateDoctorDto>
{
    public CreateDoctorValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(100).WithMessage("Name must not exceed 100 characters");

        RuleFor(x => x.Specialization)
            .NotEmpty().WithMessage("Specialization is required")
            .MaximumLength(150).WithMessage("Specialization must not exceed 150 characters");

        RuleFor(x => x.UserId)
            .GreaterThan(0).WithMessage("UserId must be a valid id");
    }
}