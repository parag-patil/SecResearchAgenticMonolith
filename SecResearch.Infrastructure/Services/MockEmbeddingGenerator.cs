using Microsoft.Extensions.AI;
using Microsoft.SemanticKernel;

namespace SecResearch.Infrastructure.Services;

public class MockEmbeddingGenerator : IEmbeddingGenerator<string, Embedding<float>>, IServiceProvider
{
    public async Task<Embedding<float>> GenerateAsync(string input, EmbeddingGenerationOptions? options = null, CancellationToken cancellationToken = default)
    {
        return new Embedding<float>(new float[1536]);
    }

    public async Task<GeneratedEmbeddings<Embedding<float>>> GenerateAsync(IEnumerable<string> inputs, EmbeddingGenerationOptions? options = null, CancellationToken cancellationToken = default)
    {
        var embeddings = inputs.Select(input => new Embedding<float>(new float[1536]));

        return new GeneratedEmbeddings<Embedding<float>>(embeddings);
    }

    public object? GetService(Type serviceType) => null;

    public object? GetService(Type serviceType, object? parameter) => null;

    public void Dispose() { }
}
