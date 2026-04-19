using Microsoft.SemanticKernel;
using SecResearch.Application.Interfaces;
using System.ComponentModel;

namespace SecResearch.Infrastructure.Plugins;

public class RagPlugin(IRagService ragService)
{
    [KernelFunction, Description("Performs a deep research query using Retrieval-Augmented Generation (RAG) to answer questions based on SEC filings.")]
    public async Task<string> ResearchAsync(
        [Description("The natural language query or question to research.")] string query,
        CancellationToken ct = default)
    {
        return await ragService.PerformRagAsync(query, ct);
    }
}
