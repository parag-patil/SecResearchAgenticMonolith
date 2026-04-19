using Microsoft.SemanticKernel;
using SecResearch.Application.Interfaces;

namespace SecResearch.Infrastructure.Agents;

public class ResearchAgent(Kernel kernel) : IResearchAgent
{
    public async Task<string> AskAsync(string prompt, CancellationToken ct = default)
    {
        var result = await kernel.InvokePromptAsync(prompt, new KernelArguments(new PromptExecutionSettings
        {
            FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
        }));

        return result.ToString() ?? string.Empty;
    }
}
