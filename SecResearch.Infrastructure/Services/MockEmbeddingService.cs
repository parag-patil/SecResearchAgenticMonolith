using SecResearch.Application.Interfaces;

namespace SecResearch.Infrastructure.Services;

public class MockEmbeddingService : IEmbeddingService
{
    public Task<float[]> GenerateEmbeddingAsync(string text, CancellationToken ct = default)
    {
        return Task.FromResult(new float[1536]);
    }

    public Task<float[][]> GenerateEmbeddingsAsync(IEnumerable<string> texts, CancellationToken ct = default)
    {
        return Task.FromResult(texts.Select(_ => new float[1536]).ToArray());
    }
}
