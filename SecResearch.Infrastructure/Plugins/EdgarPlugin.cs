using Microsoft.SemanticKernel;
using SecResearch.Application.Interfaces;
using System.ComponentModel;
using System.Text;

namespace SecResearch.Infrastructure.Plugins;

public class EdgarPlugin(IEdgarClient edgarClient)
{
    [KernelFunction, Description("Finds SEC filings for a given company ticker.")]
    public async Task<string> GetFilingsForTickerAsync(
        [Description("The stock ticker symbol of the company (e.g., AAPL)")] string ticker,
        CancellationToken ct = default)
    {
        var filings = await edgarClient.GetFilingsForTickerAsync(ticker, ct);
        var sb = new StringBuilder();
        foreach (var filing in filings)
        {
            sb.AppendLine($"{filing.FilingType} ({filing.FiledDate:yyyy}) - Accession Number: {filing.SecAccessionNumber}");
        }
        return sb.ToString();
    }
}
