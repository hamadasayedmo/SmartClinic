using FluentValidation;
using SmartClinic.Application.DTOs.Patient;

namespace SmartClinic.Application.Validators.Patient;

public class CreatePatientValidator : AbstractValidator<CreatePatientDto>
{
    public CreatePatientValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(100);

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Phone is required")
            .Matches(@"^\+?[0-9]{7,20}$")
            .WithMessage("Phone number is not valid");

        RuleFor(x => x.Gender)
            .IsInEnum()
            .WithMessage("Invalid gender value");

        RuleFor(x => x.DateOfBirth)
            .NotEmpty()
            .LessThan(DateTime.Today)
            .WithMessage("Date of birth must be in the past")
            .GreaterThan(DateTime.Today.AddYears(-120))
            .WithMessage("Date of birth is not valid");
    }
}