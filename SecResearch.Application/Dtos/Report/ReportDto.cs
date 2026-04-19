namespace SecResearch.Application.Dtos.Report;

public record ReportDto(Guid Id, Guid FilingId, byte[] RawContent, string ExtractedText, string MetadataJson);
