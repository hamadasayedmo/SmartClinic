using FluentValidation;
using SmartClinic.Application.DTOs.Prescription;
using SmartClinic.Domain.Enums;

namespace SmartClinic.Application.Validators.Prescription;

public class UpdatePrescriptionValidator
    : AbstractValidator<UpdatePrescriptionDto>
{
    public UpdatePrescriptionValidator()
    {
        RuleFor(x => x.Items)
            .NotEmpty()
            .WithMessage("At least one medicine is required");

        RuleForEach(x => x.Items)
            .SetValidator(new PrescriptionItemValidator());

        RuleFor(x => x.Status)
            .Must(status =>
                status == null ||
                Enum.IsDefined(typeof(PrescriptionStatus), status.Value))
            .WithMessage("Invalid prescription status");
    }
}