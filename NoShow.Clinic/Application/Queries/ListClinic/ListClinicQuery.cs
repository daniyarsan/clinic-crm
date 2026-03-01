using MediatR;

namespace NoShow.Clinic.Application.Queries.ListClinic;

public record ListClinicQuery() 
    : IRequest<ListClinicResponse>;