using AIChat.Application.Behaviors;
using AIChat.Infrastructure;
using ChatAppwithAI.Extensions;
using ChatAppwithAI.Middleware;
using FluentValidation;
using MediatR;
using Serilog;

// ─────────────────────────────────────────────────────────────────────────────
// Bootstrap Serilog before anything else so startup errors are captured.
// ─────────────────────────────────────────────────────────────────────────────
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

try
{
    Log.Information("Starting AIChat API");

    var builder = WebApplication.CreateBuilder(args);

    // ─── Serilog ──────────────────────────────────────────────────────────────
    builder.Host.UseSerilog();

    // ─── Controllers + Swagger ───────────────────────────────────────────────
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
        {
            Title    = "AIChat API",
            Version  = "v1",
            Description = "Production-grade AI Chat backend — .NET 10 + Semantic Kernel + HuggingFace."
        });
    });

    // ─── Global Exception Handling ────────────────────────────────────────────
    // ProblemDetails middleware + our custom IExceptionHandler implementation.
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddProblemDetails();

    // ─── Infrastructure layer (EF Core + AI) ─────────────────────────────────
    // All database and AI registrations live in AIChat.Infrastructure.
    // The API project only calls this extension method — it knows nothing about
    // DbContext, Semantic Kernel, or HuggingFace implementation details.
    builder.Services.AddInfrastructure(builder.Configuration);

    // ─── Application layer (MediatR + FluentValidation) ──────────────────────
    var applicationAssembly = typeof(AIChat.Application.Abstractions.Messaging.ICommand).Assembly;

    builder.Services.AddMediatR(cfg =>
    {
        cfg.RegisterServicesFromAssembly(applicationAssembly);
        cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
        cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
    });

    builder.Services.AddValidatorsFromAssembly(applicationAssembly);

    // ─────────────────────────────────────────────────────────────────────────
    var app = builder.Build();
    // ─────────────────────────────────────────────────────────────────────────

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
        app.MapGet("/", () => Results.Redirect("/swagger"));
    }

    app.UseExceptionHandler();
    app.UseHttpsRedirection();
    app.MapControllers();

    // ─── Apply EF Core migrations on startup (Development only) ──────────────
    // In production you would run migrations as a separate deployment step.
    if (app.Environment.IsDevelopment())
    {
        await app.ApplyMigrationsAsync();
    }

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
