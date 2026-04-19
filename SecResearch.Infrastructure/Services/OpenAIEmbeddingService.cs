using Microsoft.Extensions.AI;
using SecResearch.Application.Interfaces;

namespace SecResearch.Infrastructure.Services;

public class OpenAIEmbeddingService(IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator) : IEmbeddingService
{
    public async Task<float[]> GenerateEmbeddingAsync(string text, CancellationToken ct = default)
    {
        var embedding = await embeddingGenerator.GenerateAsync(text, cancellationToken: ct);
        return embedding.Vector.ToArray();
    }

    public async Task<float[][]> GenerateEmbeddingsAsync(IEnumerable<string> texts, CancellationToken ct = default)
    {
        var embeddings = await embeddingGenerator.GenerateAsync(texts.ToList(), cancellationToken: ct);
        return embeddings.Select(e => e.Vector.ToArray()).ToArray();
    }
}
