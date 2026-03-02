using MediatR;

namespace NoShow.Clinic.Application.Commands.CreateClinic;

public record CreateClinicCommand(
    string Name,
    string Timezone
) : IRequest<Guid>;