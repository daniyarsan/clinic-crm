using MediatR;

namespace NoShow.Patients.Application.Commands;

public record CreateOrGetPatientCommand(
    Guid ClinicId,
    string Name,
    string Phone,
    string? Email
) : IRequest<Guid>;