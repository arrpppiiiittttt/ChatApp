using AIChat.Infrastructure.AI;
using AIChat.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;

namespace AIChat.Infrastructure;

/// <summary>
/// Registers all Infrastructure services into the DI container.
/// Called once from the API composition root (Program.cs).
///
/// The API project knows this extension method exists — but knows nothing about
/// what is registered inside it. This is the correct way to maintain the
/// Clean Architecture boundary between API and Infrastructure.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ── Database (EF Core) ────────────────────────────────────────────────
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is not configured. " +
                "Add it to appsettings.json or environment variables.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        // ── AI Configuration ──────────────────────────────────────────────────
        // AiSettings bound from:
        //   1. appsettings.json (Provider, ModelId — non-sensitive)
        //   2. User Secrets in Development (ApiKey)
        //   3. Environment variable AiSettings__ApiKey in Production/Docker
        services.Configure<AiSettings>(configuration.GetSection(AiSettings.SectionName));

        // ── Semantic Kernel (Infrastructure only) ─────────────────────────────
        // Kernel is Singleton: it's stateless and expensive to create.
        // The IChatCompletionService it wraps is thread-safe and long-lived.
        services.AddSingleton<Kernel>(sp =>
        {
            var settings = sp.GetRequiredService<IOptions<AiSettings>>().Value;

            var kernelBuilder = Kernel.CreateBuilder();

            // AddHuggingFaceChatCompletion registers an IChatCompletionService
            // inside the Kernel's internal service provider.
            // The endpoint parameter targets HuggingFace Inference API.
            kernelBuilder.AddHuggingFaceChatCompletion(
                model:    settings.ModelId,
                apiKey:   settings.ApiKey,
                endpoint: settings.Endpoint is not null
                    ? new Uri(settings.Endpoint)
                    : null);

            return kernelBuilder.Build();
        });

        // ── AI Service ────────────────────────────────────────────────────────
        // SemanticKernelChatService implements IChatService using the Kernel above.
        // To switch to the direct-HttpClient implementation, comment the first
        // line and uncomment the second. The Application layer is unaffected.
        services.AddScoped<IChatService, SemanticKernelChatService>();
        // services.AddHttpClient<IChatService, HuggingFaceChatService>();

        return services;
    }
}
