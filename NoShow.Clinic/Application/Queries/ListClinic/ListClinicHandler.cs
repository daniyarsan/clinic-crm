using MediatR;
using Microsoft.EntityFrameworkCore;
using NoShow.Clinic.Infrastructure;

namespace NoShow.Clinic.Application.Queries.ListClinic;

public class ListClinicHandler(ClinicDbContext db) : IRequestHandler<ListClinicQuery, ListClinicResponse>
{
    public async Task<ListClinicResponse> Handle(ListClinicQuery request, CancellationToken cancellationToken)
    {
        var clinics = await db.Clinics
            .AsNoTracking()
            .Select(x => new ClinicItem(
                x.Id,
                x.Name))
            .ToListAsync(cancellationToken);

        return new ListClinicResponse
        {
            Clinics = clinics
        };
    }
}