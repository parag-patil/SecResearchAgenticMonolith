using MediatR;
using SecResearch.Application.Dtos.Filing;
using SecResearch.Application.Interfaces;
using SecResearch.Domain.Entities;
using SecResearch.Domain.Enums;

namespace SecResearch.Application.Features.Filings.Commands;

public record CreateFilingCommand(Guid CompanyId, string SecAccessionNumber, string FilingType, DateTime FiledDate) : IRequest<FilingDto>;

public class CreateFilingCommandHandler(IFilingRepository filingRepository)
    : IRequestHandler<CreateFilingCommand, FilingDto>
{
    public async Task<FilingDto> Handle(CreateFilingCommand request, CancellationToken cancellationToken)
    {
        var filing = new Filing
        {
            Id = Guid.NewGuid(),
            CompanyId = request.CompanyId,
            SecAccessionNumber = request.SecAccessionNumber,
            FilingType = request.FilingType,
            FiledDate = request.FiledDate,
            Status = FilingStatus.Pending
        };

        await filingRepository.AddAsync(filing, cancellationToken);

        return new FilingDto(filing.Id, filing.CompanyId, filing.SecAccessionNumber, filing.FilingType, filing.FiledDate);
    }
}
