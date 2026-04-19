using MediatR;
using SecResearch.Application.Dtos.Report;
using SecResearch.Application.Interfaces;
using SecResearch.Domain.Entities;

namespace SecResearch.Application.Features.Reports.Queries;

public record GetReportByFilingIdQuery(Guid FilingId) : IRequest<ReportDto?>;

public class GetReportByFilingIdQueryHandler(IReportRepository reportRepository)
    : IRequestHandler<GetReportByFilingIdQuery, ReportDto?>
{
    public async Task<ReportDto?> Handle(GetReportByFilingIdQuery request, CancellationToken cancellationToken)
    {
        var report = await reportRepository.GetByFilingIdAsync(request.FilingId, cancellationToken);

        if (report == null) return null;

        return new ReportDto(
            report.Id,
            report.FilingId,
            report.RawContent,
            report.ExtractedText,
            report.Metadata.ToString() ?? "{}"
        );
    }
}
