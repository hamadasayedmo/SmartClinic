using FluentValidation;
using SmartClinic.Application.DTOs.Patient;

namespace SmartClinic.Application.Validators.Patient;

public class PatientSearchDtoValidator : AbstractValidator<PatientSearchDto>
{
    public PatientSearchDtoValidator()
    {
        RuleFor(x => x)
            .Must(x => !string.IsNullOrWhiteSpace(x.Name) || !string.IsNullOrWhiteSpace(x.Phone))
            .WithMessage("You must provide at least Name or Phone to search.");

        RuleFor(x => x.Name)
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.Name));

        RuleFor(x => x.Phone)
            .MaximumLength(20)
            .When(x => !string.IsNullOrWhiteSpace(x.Phone));
    }
}