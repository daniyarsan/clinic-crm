using MediatR;
using Microsoft.EntityFrameworkCore;
using NoShow.Clinics.Infrastructure;

namespace NoShow.Clinics.Application.Queries.GetClinicById;

public class GetClinicByIdHandler(ClinicDbContext db) : IRequestHandler<GetClinicByIdQuery, GetClinicByIdResponse>
{
    public async Task<GetClinicByIdResponse> Handle(
        GetClinicByIdQuery request,
        CancellationToken cancellationToken)
    {
        var clinic = await db.Clinics
            .Where(x => x.Id == request.Id)
            .Select(x => new GetClinicByIdResponse
            {
                Id = x.Id,
                Name = x.Name
            }).FirstAsync(cancellationToken);

        if (clinic is null)
            throw new Exception("Clinic not found");

        return clinic;
    }
}