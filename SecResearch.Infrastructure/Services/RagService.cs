using Microsoft.SemanticKernel;
using SecResearch.Application.Interfaces;

namespace SecResearch.Infrastructure.Services;

public class RagService(
    IEmbeddingService embeddingService,
    IReportRepository reportRepository,
    Kernel kernel) : IRagService
{
    public async Task<string> PerformRagAsync(string query, CancellationToken ct = default)
    {
        // 1. Retrieve
        var embedding = await embeddingService.GenerateEmbeddingAsync(query, ct);
        var relevantReports = await reportRepository.GetTopRelevantReportsAsync(embedding, 3, ct);

        var context = string.Join("\n\n--- Report Content ---\n\n", relevantReports.Select(r => r.ExtractedText));

        // 2. Augment & 3. Generate
        var prompt = $"""
            You are a financial research assistant. Use the following retrieved report content to answer the user's question.
            If the answer is not in the context, say you don't know.

            Context:
            {context}

            Question:
            {query}

            Answer:
            """;

        var arguments = new KernelArguments();
        arguments["execution_settings"] = new PromptExecutionSettings
        {
            FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
        };

        var result = await kernel.InvokePromptAsync(prompt, arguments);

        return result.ToString() ?? string.Empty;
    }
}
