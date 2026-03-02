using FastEndpoints;
using FastEndpoints.Security;
using MediatR;
using NoShow.Clinic;
using NoShow.Clinic.Application.Behaviors;
using NoShow.Identity;
using Serilog;

var logger = Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

logger.Information("Application starting...");

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog();

builder.Services.AddOpenApi();

var jwtKey = builder.Configuration["Jwt:Key"]
             ?? throw new Exception("JWT key missing");

builder.Services
    .AddFastEndpoints()
    .AddAuthenticationJwtBearer(o => { o.SigningKey = jwtKey; })
    .AddAuthorization();

builder.Services
    .AddClinicServices(builder.Configuration, logger)
    .AddIdentityModule(builder.Configuration, logger);
// .AddPatientServices(builder.Configuration, logger)
// .AddAppointmentServices(builder.Configuration, logger);

builder.Services.AddTransient(typeof(IPipelineBehavior<,>),
    typeof(ValidationBehavior<,>));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) app.MapOpenApi();

app.UseAuthentication();
app.UseAuthorization();
app.UseFastEndpoints();

app.Run();