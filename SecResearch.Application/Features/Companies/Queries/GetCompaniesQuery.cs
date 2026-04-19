using MediatR;
using SecResearch.Application.Dtos.Company;
using SecResearch.Application.Interfaces;
using SecResearch.Domain.Entities;

namespace SecResearch.Application.Features.Companies.Queries;

public record GetCompaniesQuery() : IRequest<IEnumerable<CompanyDto>>;

public class GetCompaniesQueryHandler(ICompanyRepository companyRepository)
    : IRequestHandler<GetCompaniesQuery, IEnumerable<CompanyDto>>
{
    public async Task<IEnumerable<CompanyDto>> Handle(GetCompaniesQuery request, CancellationToken cancellationToken)
    {
        var companies = await companyRepository.GetAllAsync(cancellationToken);
        return companies.Select(c => new CompanyDto(c.Id, c.Ticker, c.Name));
    }
}
