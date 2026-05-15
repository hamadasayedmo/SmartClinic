using FluentValidation;
using SmartClinic.Application.DTOs.MedicalRecord;

namespace SmartClinic.Application.Validators.MedicalRecord;

public class UpdateMedicalRecordValidator : AbstractValidator<UpdateMedicalRecordDto>
{
    public UpdateMedicalRecordValidator()
    {
        RuleFor(x => x.Diagnosis)
            .NotEmpty().WithMessage("Diagnosis is required")
            .MaximumLength(500).WithMessage("Diagnosis must not exceed 500 characters");

        RuleFor(x => x.Notes)
            .MaximumLength(2000).WithMessage("Notes must not exceed 2000 characters");
    }
}