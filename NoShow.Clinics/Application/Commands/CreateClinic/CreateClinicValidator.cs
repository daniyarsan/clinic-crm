using FluentValidation;

namespace NoShow.Clinics.Application.Commands.CreateClinic;

public class CreateClinicValidator
    : AbstractValidator<CreateClinicCommand>
{
    public CreateClinicValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);
    }
}