using FluentValidation;
using SmartClinic.Application.DTOs.Prescription;

public class PrescriptionItemValidator
    : AbstractValidator<PrescriptionItemDto>
{
    public PrescriptionItemValidator()
    {
        RuleFor(x => x.MedicineName)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("Medicine name is required and max 100 characters");

        RuleFor(x => x.Dosage)
            .NotEmpty()
            .MaximumLength(50)
            .WithMessage("Dosage is required");

        RuleFor(x => x.Frequency)
            .NotEmpty()
            .MaximumLength(50)
            .WithMessage("Frequency is required");

        RuleFor(x => x.Instructions)
            .MaximumLength(500)
            .When(x => x.Instructions != null);
    }
}