using MediatR;

namespace NoShow.Clinic.Application.Queries.GetClinicById;

public record GetClinicByIdQuery(Guid Id) 
    : IRequest<GetClinicByIdResponse>;