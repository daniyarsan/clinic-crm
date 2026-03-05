using MediatR;

namespace NoShow.Clinics.Application.Queries.ListClinic;

public record ListClinicQuery : IRequest<ListClinicResponse>;