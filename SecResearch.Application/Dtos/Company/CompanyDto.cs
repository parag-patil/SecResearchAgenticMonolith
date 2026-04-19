namespace SecResearch.Application.Dtos.Company;

public record CompanyDto(Guid Id, string Ticker, string Name);

public record CreateCompanyRequest(string Ticker, string Name);
