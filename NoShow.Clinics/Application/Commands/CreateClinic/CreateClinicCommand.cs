using MediatR;

namespace NoShow.Clinics.Application.Commands.CreateClinic;

public record CreateClinicCommand(
    string Name,
    string Timezone
) : IRequest<Guid>;