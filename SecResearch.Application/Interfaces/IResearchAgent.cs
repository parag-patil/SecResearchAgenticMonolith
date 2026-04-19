namespace SecResearch.Application.Interfaces;

public interface IResearchAgent
{
    Task<string> AskAsync(string prompt, CancellationToken ct = default);
}
