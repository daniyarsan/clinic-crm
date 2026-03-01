using NoShow.Clinic.Application.CreateClinic;

namespace NoShow.Clinic.Application.Commands.CreateClinic;
using FluentValidation;

public class CreateClinicValidator 
    : AbstractValidator<CreateClinicCommand>
{
    public CreateClinicValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Address)
            .NotEmpty();
    }
}