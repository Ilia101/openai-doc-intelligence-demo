using DocIntelligence.Core.Interfaces;
using DocIntelligence.Core.Services;
using DocIntelligence.Infrastructure.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.SemanticKernel;

namespace DocIntelligence.Infrastructure;

public static class InfrastructureServiceExtensions
{
    /// <summary>
    /// Registers all infrastructure services including Semantic Kernel and AI pipeline components.
    /// Requires appsettings section "OpenAI" with keys "ApiKey", "ModelId", "EmbeddingModelId".
    /// Optionally "AzureOpenAI" section for Azure-hosted models.
    /// </summary>
    public static IServiceCollection AddDocumentIntelligenceInfrastructure(
        this IServiceCollection services,
        IConfiguration          configuration)
    {
        // ── Semantic Kernel ──────────────────────────────────────────────────
        var kernelBuilder = Kernel.CreateBuilder();

        var azureSection = configuration.GetSection("AzureOpenAI");
        var openAiSection = configuration.GetSection("OpenAI");

        if (azureSection.Exists() && !string.IsNullOrWhiteSpace(azureSection["Endpoint"]))
        {
            // Azure OpenAI (enterprise deployment)
            kernelBuilder.AddAzureOpenAIChatCompletion(
                deploymentName: azureSection["DeploymentName"] ?? "gpt-4o",
                endpoint:       azureSection["Endpoint"]!,
                apiKey:         azureSection["ApiKey"]!);
        }
        else
        {
            // Standard OpenAI
            kernelBuilder.AddOpenAIChatCompletion(
                modelId: openAiSection["ModelId"] ?? "gpt-4o",
                apiKey:  openAiSection["ApiKey"]  ?? throw new InvalidOperationException(
                    "OpenAI API key not configured. Add OpenAI:ApiKey to appsettings.json"));
        }

        services.AddSingleton(kernelBuilder.Build());

        // ── Pipeline services ────────────────────────────────────────────────
        services.AddScoped<IDocumentClassifier,          SemanticKernelClassifier>();
        services.AddScoped<IDocumentExtractor,           SemanticKernelExtractor>();
        services.AddScoped<IExtractionValidator,         ExtractionValidator>();
        services.AddScoped<IDocumentIntelligenceService, DocumentIntelligenceService>();

        return services;
    }
}
