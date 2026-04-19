namespace SecResearch.Domain.Interfaces;

using SecResearch.Domain.Entities;

public interface IFilingRepository
{
    Task<IEnumerable<Filing>> GetByCompanyIdAsync(Guid companyId, CancellationToken ct = default);
    Task<Filing?> GetByAccessionNumberAsync(string accessionNumber, CancellationToken ct = default);
    Task AddAsync(Filing filing, CancellationToken ct = default);
}
