namespace SecResearch.Application.Interfaces;

public interface IRagService
{
    Task<string> PerformRagAsync(string query, CancellationToken ct = default);
}
