using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using RagDemo.Models;

namespace RagDemo.Services;

public class RagService
{
    private readonly EmbeddingService _embeddingService;
    private readonly VectorStoreCollection<string, DocumentChunk> _collection;
    private readonly IChatClient _chatClient;

    public RagService(
        EmbeddingService embeddingService,
        VectorStoreCollection<string, DocumentChunk> collection,
        IChatClient chatClient)
    {
        _embeddingService = embeddingService;
        _collection = collection;
        _chatClient = chatClient;
    }

    public async Task<RagResponse> AskAsync(string question, int topK = 3)
    {
        var queryEmbedding = await _embeddingService.GenerateEmbeddingAsync(question);

        var relevantChunks = new List<DocumentChunk>();
        await foreach (var result in _collection.SearchAsync(new ReadOnlyMemory<float>(queryEmbedding), topK))
        {
            relevantChunks.Add(result.Record);
        }

        var context = string.Join("\n\n", relevantChunks.Select(c => c.Content));

        var systemMessage = new ChatMessage(ChatRole.System,
            "You are a helpful assistant. Answer questions based only on the provided context. " +
            "If the answer is not in the context, say you don't have enough information to answer.");

        var userMessage = new ChatMessage(ChatRole.User,
            $"""
            Context:
            {context}
            Question: {question}
            """);

        var response = await _chatClient.GetResponseAsync([systemMessage, userMessage]);

        return new RagResponse
        {
            Answer = response.Text ?? string.Empty,
            RetrievedChunks = relevantChunks
        };
    }
}

public class RagResponse
{
    public string Answer { get; set; } = string.Empty;
    public IReadOnlyList<DocumentChunk> RetrievedChunks { get; set; } = [];
}
