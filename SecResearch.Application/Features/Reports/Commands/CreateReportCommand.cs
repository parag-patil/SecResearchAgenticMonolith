using MediatR;
using SecResearch.Application.Dtos.Report;
using SecResearch.Application.Interfaces;
using SecResearch.Domain.Entities;
using System.Text.Json;

namespace SecResearch.Application.Features.Reports.Commands;

public record CreateReportCommand(Guid FilingId, byte[] RawContent, string ExtractedText, string MetadataJson) : IRequest<ReportDto>;

public class CreateReportCommandHandler(IReportRepository reportRepository)
    : IRequestHandler<CreateReportCommand, ReportDto>
{
    public async Task<ReportDto> Handle(CreateReportCommand request, CancellationToken cancellationToken)
    {
        var report = new Report
        {
            Id = Guid.NewGuid(),
            FilingId = request.FilingId,
            RawContent = request.RawContent,
            ExtractedText = request.ExtractedText,
            Metadata = JsonDocument.Parse(request.MetadataJson)
        };

        await reportRepository.AddAsync(report, cancellationToken);

        return new ReportDto(
            report.Id,
            report.FilingId,
            report.RawContent,
            report.ExtractedText,
            request.MetadataJson
        );
    }
}
