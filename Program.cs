using LogoAdapter.Api.Application.Interfaces;
using LogoAdapter.Api.Infrastructure.Concurrency;
using LogoAdapter.Api.Infrastructure.Logo;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/logo-adapter-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Configure Logo options
builder.Services.Configure<LogoConnectionOptions>(
    builder.Configuration.GetSection(LogoConnectionOptions.SectionName));

// Register Logo services
var logoOptions = builder.Configuration
    .GetSection(LogoConnectionOptions.SectionName)
    .Get<LogoConnectionOptions>() ?? new LogoConnectionOptions();

builder.Services.AddSingleton(new LogoSemaphore(
    logoOptions.MaxComUsers, 
    logoOptions.ConnectionTimeoutSeconds));

builder.Services.AddScoped<ILogoSession, LogoSessionManager>();

// Add CORS if needed
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();
app.MapControllers();

try
{
    Log.Information("Starting LogoAdapter API");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
