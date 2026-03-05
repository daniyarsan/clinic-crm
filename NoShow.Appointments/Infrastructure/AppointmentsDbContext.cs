using MediatR;
using Microsoft.EntityFrameworkCore;
using NoShow.Appointments.Domain;
using NoShow.SharedKernel;

namespace NoShow.Appointments.Infrastructure;

public class AppointmentsDbContext(DbContextOptions<AppointmentsDbContext> options) : DbContext(options)
{
    private readonly IMediator _mediator;

    public AppointmentsDbContext(
        DbContextOptions<AppointmentsDbContext> options,
        IMediator mediator)
        : this(options)
    {
        _mediator = mediator;
    }

    internal DbSet<Appointment> Appointments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("appointments");

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppointmentsDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }


    public override async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        var entitiesWithEvents = ChangeTracker
            .Entries<BaseEntity>()
            .Where(e => e.Entity.DomainEvents.Any())
            .Select(e => e.Entity)
            .ToList();

        var domainEvents = entitiesWithEvents
            .SelectMany(e => e.DomainEvents)
            .ToList();

        var result = await base.SaveChangesAsync(cancellationToken);

        foreach (var entity in entitiesWithEvents) entity.ClearDomainEvents();

        // 4️⃣ Publish events
        foreach (var domainEvent in domainEvents) await _mediator.Publish(domainEvent, cancellationToken);

        return result;
    }
}