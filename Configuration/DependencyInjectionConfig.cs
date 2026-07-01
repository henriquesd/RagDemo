using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using Microsoft.SemanticKernel.Connectors.InMemory;
using OpenAI;
using RagDemo.Models;
using RagDemo.Services;
using System.ClientModel;

namespace RagDemo.Configuration;

public static class DependencyInjectionConfig
{
    public static IServiceCollection ResolveDependencies(
        this IServiceCollection services, IConfiguration configuration)
    {
        var apiKey = configuration["Gemini:ApiKey"] ?? throw new InvalidOperationException("Gemini API key not found. Set the 'Gemini:ApiKey' user secret or environment variable.");
        var chatModel = configuration["Gemini:ChatModel"] ?? throw new InvalidOperationException("Gemini:ChatModel not found in configuration.");
        var embeddingModel = configuration["Gemini:EmbeddingModel"] ?? throw new InvalidOperationException("Gemini:EmbeddingModel not found in configuration.");
        var endpoint = configuration["Gemini:Endpoint"] ?? throw new InvalidOperationException("Gemini:Endpoint not found in configuration.");

        var openAiClient = new OpenAIClient(
            new ApiKeyCredential(apiKey),
            new OpenAIClientOptions
            {
                Endpoint = new Uri(endpoint)
            });

        services.AddSingleton<IChatClient>(
            openAiClient.GetChatClient(chatModel).AsIChatClient());

        services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(
            openAiClient.GetEmbeddingClient(embeddingModel).AsIEmbeddingGenerator());

        var vectorStore = new InMemoryVectorStore();
        var collection = vectorStore.GetCollection<string, DocumentChunk>("knowledge-base");

        services.AddSingleton<VectorStoreCollection<string, DocumentChunk>>(collection);

        services.AddSingleton<EmbeddingService>();
        services.AddSingleton<RagService>();
        services.AddTransient<KnowledgeBaseSeeder>();

        return services;
    }
}
