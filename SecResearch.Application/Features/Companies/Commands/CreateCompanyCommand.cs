using MediatR;
using SecResearch.Application.Dtos.Company;
using SecResearch.Application.Interfaces;
using SecResearch.Domain.Entities;

namespace SecResearch.Application.Features.Companies.Commands;

public record CreateCompanyCommand(string Ticker, string Name) : IRequest<CompanyDto>;

public class CreateCompanyCommandHandler(ICompanyRepository companyRepository)
    : IRequestHandler<CreateCompanyCommand, CompanyDto>
{
    public async Task<CompanyDto> Handle(CreateCompanyCommand request, CancellationToken cancellationToken)
    {
        var company = new Company
        {
            Id = Guid.NewGuid(),
            Ticker = request.Ticker,
            Name = request.Name
        };

        await companyRepository.AddAsync(company, cancellationToken);

        return new CompanyDto(company.Id, company.Ticker, company.Name);
    }
}
