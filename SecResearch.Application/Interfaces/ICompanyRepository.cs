namespace SecResearch.Application.Interfaces;

using SecResearch.Domain.Entities;

public interface ICompanyRepository
{
    Task<Company?> GetByTickerAsync(string ticker, CancellationToken ct = default);
    Task<IEnumerable<Company>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(Company company, CancellationToken ct = default);
    Task UpdateAsync(Company company, CancellationToken ct = default);
}
