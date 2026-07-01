using Microsoft.Extensions.VectorData;
using Microsoft.SemanticKernel.Text;
using RagDemo.Data;
using RagDemo.Models;
using RagDemo.Services;

namespace RagDemo.Configuration;

public class KnowledgeBaseSeeder
{
    private readonly EmbeddingService _embeddingService;
    private readonly VectorStoreCollection<string, DocumentChunk> _collection;
    private readonly ILogger<KnowledgeBaseSeeder> _logger;

    public KnowledgeBaseSeeder(
        EmbeddingService embeddingService,
        VectorStoreCollection<string, DocumentChunk> collection,
        ILogger<KnowledgeBaseSeeder> logger)
    {
        _embeddingService = embeddingService;
        _collection = collection;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        _logger.LogInformation("Indexing knowledge base...");

        await _collection.EnsureCollectionExistsAsync();

        var total = 0;
        var documents = KnowledgeBase.GetDocuments();
        foreach (var (source, content) in documents)
        {
            var lines = TextChunker.SplitPlainTextLines(content, maxTokensPerLine: 60);
            var chunks = TextChunker.SplitPlainTextParagraphs(lines, maxTokensPerParagraph: 200, overlapTokens: 40);

            var embeddedChunks = await _embeddingService.EmbedChunksAsync(chunks, source);

            await _collection.UpsertAsync(embeddedChunks);

            total += chunks.Count;
            _logger.LogInformation("Indexed '{Source}': {Count} chunk(s)", source, chunks.Count);
        }

        _logger.LogInformation("Knowledge base ready. Total chunks: {Count}", total);
    }
}
