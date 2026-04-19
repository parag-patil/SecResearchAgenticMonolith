using Microsoft.SemanticKernel;
using SecResearch.Application.Interfaces;
using System.ComponentModel;

namespace SecResearch.Infrastructure.Plugins;

public class ReportPlugin(IReportRepository reportRepository)
{
    [KernelFunction, Description("Retrieves the extracted text content from a specific report filing.")]
    public async Task<string> GetReportContentAsync(
        [Description("The unique identifier (Guid) of the filing/report")] Guid filingId,
        CancellationToken ct = default)
    {
        var report = await reportRepository.GetByFilingIdAsync(filingId, ct);
        if (report == null)
        {
            return $"No report found for filing ID: {filingId}";
        }

        return report.ExtractedText;
    }
}
