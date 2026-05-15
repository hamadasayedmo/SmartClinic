using FluentValidation;
using SmartClinic.Application.DTOs.Prescription;

public class CreatePrescriptionValidator
    : AbstractValidator<CreatePrescriptionDto>
{
    public CreatePrescriptionValidator()
    {
        RuleFor(x => x.MedicalRecordId)
            .GreaterThan(0)
            .WithMessage("MedicalRecordId is required");

        RuleFor(x => x.Items)
            .NotEmpty()
            .WithMessage("Prescription must contain at least one medicine");

        RuleForEach(x => x.Items)
            .SetValidator(new PrescriptionItemValidator());
    }
}