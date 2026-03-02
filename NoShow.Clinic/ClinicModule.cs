using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NoShow.Clinic.Infrastructure;
using Serilog;

namespace NoShow.Clinic;

public static class ClinicModule
{
    public static IServiceCollection AddClinicServices(
        this IServiceCollection services,
        ConfigurationManager config,
        ILogger logger
    )
    {
        var assembly = typeof(ClinicModule).Assembly;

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