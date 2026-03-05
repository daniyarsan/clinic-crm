using MediatR;

namespace NoShow.Clinics.Application.Queries.GetClinicById;

public record GetClinicByIdQuery(Guid Id)
    : IRequest<GetClinicByIdResponse>;