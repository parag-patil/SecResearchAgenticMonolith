using UglyToad.PdfPig;
using SecResearch.Application.Interfaces;
using System.Text;

namespace SecResearch.Infrastructure.Clients;

public class PdfService : IPdfService
{
    private const int MaxExtractedTextLength = 1_000_000; // Limit to 1MB of text

    public async Task<string> ExtractTextAsync(byte[] rawContent, CancellationToken ct = default)
    {
        try
        {
            using var stream = new MemoryStream(rawContent);
            using var document = UglyToad.PdfPig.PdfDocument.Open(stream);

            var textBuilder = new StringBuilder();
            foreach (var page in document.GetPages())
            {
                if (textBuilder.Length > MaxExtractedTextLength) break;
                textBuilder.AppendLine(page.Text);
            }

            return await Task.FromResult(textBuilder.ToString());
        }
        catch (Exception ex)
        {
            // In a real app, we would log this.
            throw new InvalidOperationException("Failed to extract text from PDF.", ex);
        }
    }
}
