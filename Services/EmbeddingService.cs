using Microsoft.Extensions.AI;
using RagDemo.Models;

namespace RagDemo.Services;

public class EmbeddingService
{
    private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddingGenerator;

    public EmbeddingService(IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator)
    {
        _embeddingGenerator = embeddingGenerator;
    }

    public async Task<float[]> GenerateEmbeddingAsync(string text)
    {
        var embeddings = await _embeddingGenerator.GenerateAsync([text]);
        return embeddings[0].Vector.ToArray();
    }

    public async Task<IReadOnlyList<DocumentChunk>> EmbedChunksAsync(
        IEnumerable<string> chunks, string source)
    {
        var result = new List<DocumentChunk>();
        var chunkList = chunks.ToList();

        var embeddings = await _embeddingGenerator.GenerateAsync(chunkList);

        for (var i = 0; i < chunkList.Count; i++)
        {
            result.Add(new DocumentChunk
            {
                Id = $"{source}-{i}",
                Content = chunkList[i],
                Source = source,
                Embedding = embeddings[i].Vector.ToArray()
            });
        }

        return result;
    }
}
