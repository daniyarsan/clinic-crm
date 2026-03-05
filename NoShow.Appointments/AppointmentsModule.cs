using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NoShow.Appointments.Infrastructure;
using Serilog;

namespace NoShow.Appointments;

public static class AppointmentsModule
{
    public static IServiceCollection AddAppointmentsService(
        this IServiceCollection services,
        ConfigurationManager config,
        ILogger logger
    )
    {
        var assembly = typeof(AppointmentsModule).Assembly;

        var connectionString = config.GetConnectionString("DefaultConnection");

        // DbContext
        services.AddDbContext<AppointmentsDbContext>(options =>
            options.UseNpgsql(connectionString));

        // MediatR (handlers inside this module)
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(assembly));

        // FluentValidation (validators inside this module)
        services.AddValidatorsFromAssembly(assembly);

        logger.Information("{Module} module service is registered.", "Appointments");

        return services;
    }
}