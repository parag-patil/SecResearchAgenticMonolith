using MediatR;
using SecResearch.Application.Dtos.Filing;
using SecResearch.Application.Interfaces;
using SecResearch.Domain.Entities;

namespace SecResearch.Application.Features.Filings.Queries;

public record GetFilingsByCompanyQuery(Guid CompanyId) : IRequest<IEnumerable<FilingDto>>;

public class GetFilingsByCompanyQueryHandler(IFilingRepository filingRepository)
    : IRequestHandler<GetFilingsByCompanyQuery, IEnumerable<FilingDto>>
{
    public async Task<IEnumerable<FilingDto>> Handle(GetFilingsByCompanyQuery request, CancellationToken cancellationToken)
    {
        var filings = await filingRepository.GetByCompanyIdAsync(request.CompanyId, cancellationToken);
        return filings.Select(f => new FilingDto(f.Id, f.CompanyId, f.SecAccessionNumber, f.FilingType, f.FiledDate));
    }
}
