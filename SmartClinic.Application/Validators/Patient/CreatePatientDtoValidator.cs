using FluentValidation;
using SmartClinic.Application.DTOs.Patient;
using SmartClinic.Domain.Enums;

namespace SmartClinic.Application.Validators.Patient;

public class CreatePatientDtoValidator
    : AbstractValidator<CreatePatientDto>
{
    public CreatePatientDtoValidator()
    {
        RuleFor(x => x.Name)
            .Cascade(CascadeMode.StopOnFirstFailure)
            .NotEmpty()
                .WithMessage("Patient name is required.")
            .MinimumLength(3)
                .WithMessage("Patient name must be at least 3 characters.")
            .MaximumLength(100)
                .WithMessage("Patient name must not exceed 100 characters.");


        RuleFor(x => x.Phone)
            .Cascade(CascadeMode.StopOnFirstFailure)
            .NotEmpty()
                .WithMessage("Phone number is required.")
            .Matches(@"^\+?[1-9]\d{6,19}$")
                .WithMessage("Phone number format is invalid.");


        RuleFor(x => x.Gender)
            .IsInEnum()
                .WithMessage("Invalid gender value.");



        RuleFor(x => x.DateOfBirth)
            .Cascade(CascadeMode.StopOnFirstFailure)
            .NotEmpty()
                .WithMessage("Date of birth is required.")
            .LessThan(DateTime.Today)
                .WithMessage("Date of birth must be in the past.")
            .GreaterThan(DateTime.Today.AddYears(-120))
                .WithMessage("Date of birth is not valid.");
    }
}


