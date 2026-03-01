using MediatR;
using Microsoft.EntityFrameworkCore;
using NoShow.Clinic.Infrastructure;

namespace NoShow.Clinic.Application.Queries.GetClinicById;

public class GetClinicByIdHandler(ClinicDbContext _db) : IRequestHandler<GetClinicByIdQuery, GetClinicByIdResponse>
{
    public async Task<GetClinicByIdResponse> Handle(
        GetClinicByIdQuery request,
        CancellationToken cancellationToken)
    {
        var clinic = await _db.Clinics
            .Where(x => x.Id == request.Id)
            .Select(x => new GetClinicByIdResponse
            {
                Id = x.Id,
                Name = x.Name,
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (clinic is null)
            throw new Exception("Clinic not found");

        return clinic;
    }
}