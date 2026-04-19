using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;
using Microsoft.Extensions.AI;
using SecResearch.Application.Interfaces;
using SecResearch.Infrastructure.Clients;
using SecResearch.Infrastructure.Workers;
using SecResearch.Infrastructure.Agents;
using SecResearch.Infrastructure.Plugins;
using SecResearch.Infrastructure.Services;

namespace SecResearch.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddEdgarClient(this IServiceCollection services)
    {
        services.AddHttpClient<IEdgarClient, EdgarClient>(client =>
        {
            client.BaseAddress = new Uri("https://www.sec.gov/");
            client.DefaultRequestHeaders.UserAgent.ParseAdd("StockForge/1.0 (paddy@stockforge.ai)");
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        return services;
    }

    public static IServiceCollection AddResearchAgent(this IServiceCollection services)
    {
        services.AddTransient<Kernel>(sp =>
        {
            var builder = Kernel.CreateBuilder();

            // In a real app, you would configure the AI model (e.g. OpenAI or Azure OpenAI) here.
            // For now, we'll assume the model is configured via environment variables.

            builder.Plugins.AddFromType<EdgarPlugin>();
            builder.Plugins.AddFromType<ReportPlugin>();
            builder.Plugins.AddFromType<RagPlugin>();

            return builder.Build();
        });

        services.AddScoped<IResearchAgent, ResearchAgent>();
        return services;
    }


    public static IHostBuilder AddFilingBackgroundWorker(this IHostBuilder host)
    {
        host.ConfigureServices((context, services) => services.AddHostedService<FilingDownloadWorker>());
        return host;
    }

    public static IServiceCollection AddEmbeddingServices(this IServiceCollection services, IConfiguration configuration)
    {
        // In a real app, you would configure the OpenAI client here using the configuration.
        // For now, we'll register a mock generator to satisfy the dependency.
        services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>, MockEmbeddingGenerator>();
        services.AddSingleton<IEmbeddingService, OpenAIEmbeddingService>();
        return services;
    }

    public static IServiceCollection AddRagServices(this IServiceCollection services)
    {
        services.AddScoped<IRagService, RagService>();
        return services;
    }
}
