using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OtelierFunctionHotelBooking.Data;
using OtelierFunctionHotelBooking.Middleware;
using OtelierFunctionHotelBooking.Services;
using Serilog;

var builder = FunctionsApplication.CreateBuilder(args);

// Optional telemetry
builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights();

// Add EF Core with PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
{
    var conn = builder.Configuration.GetConnectionString("DefaultConnection");
    options.UseNpgsql(conn);
});

// Register JWT validator
builder.Services.AddSingleton<RealJwtValidator>();

// Register EmailService
builder.Services.AddSingleton<EmailService>();

// Add HTTP client support
builder.Services.AddHttpClient();

// Optional: Serilog for structured logging
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .WriteTo.Console()
    .CreateLogger();

builder.Logging.AddSerilog(Log.Logger);

// Build and run
builder.Build().Run();
