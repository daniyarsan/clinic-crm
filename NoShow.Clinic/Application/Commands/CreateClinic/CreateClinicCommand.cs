using MediatR;

namespace NoShow.Clinic.Application.CreateClinic;

public record CreateClinicCommand(
    string Name,
    string Address
) : IRequest<Guid>;