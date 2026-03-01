using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NoShow.Clinic.Domain;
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
        string? connectionString = config.GetConnectionString("DefaultConnection");
        services.AddDbContext<ClinicDbContext>(options =>
            options.UseNpgsql(connectionString));
        
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(
                typeof(ClinicModule).Assembly));
        
        logger.Information("{Module} module service is registered.", "Clinic");
        
        return services;
    }
}