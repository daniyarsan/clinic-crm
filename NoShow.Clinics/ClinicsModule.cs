using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NoShow.Clinics.Infrastructure;
using Serilog;

namespace NoShow.Clinics;

public static class ClinicsModule
{
    public static IServiceCollection AddClinicsServices(
        this IServiceCollection services,
        ConfigurationManager config,
        ILogger logger
    )
    {
        var assembly = typeof(ClinicsModule).Assembly;

        var connectionString = config.GetConnectionString("DefaultConnection");

        // DbContext
        services.AddDbContext<ClinicDbContext>(options =>
            options.UseNpgsql(connectionString));

        // MediatR (handlers inside this module)
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(assembly));

        // FluentValidation (validators inside this module)
        services.AddValidatorsFromAssembly(assembly);

        logger.Information("{Module} module service is registered.", "Clinic");

        return services;
    }
}