using System.Text.Json;

namespace SecResearch.Domain.Entities;

public class Report
{
    public Guid Id { get; set; }
    public required Guid FilingId { get; set; }
    public required byte[] RawContent { get; set; }
    public required string ExtractedText { get; set; }
    public required JsonDocument Metadata { get; set; }
    public float[]? Embedding { get; set; }
}
