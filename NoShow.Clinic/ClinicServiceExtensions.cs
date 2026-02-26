using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NoShow.Clinic.Domain;

namespace NoShow.Clinic;

public static class ClinicServiceExtensions
{
    public static IServiceCollection AddClinicServices(
        this IServiceCollection services,
        ConfigurationManager config
    )
    {
        string? connectionString = config.GetConnectionString("DefaultConnection");
        services.AddDbContext<ClinicDbContext>(options =>
            options.UseNpgsql(connectionString));
        services.AddScoped<IClinicRepository, EfClinicRepository>();
        services.AddScoped<IClinicService, ClinicService>();
        
        return services;
    }
}