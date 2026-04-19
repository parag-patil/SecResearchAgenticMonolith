namespace SecResearch.Application.Interfaces;

public interface IPdfService
{
    Task<string> ExtractTextAsync(byte[] rawContent, CancellationToken ct = default);
}
