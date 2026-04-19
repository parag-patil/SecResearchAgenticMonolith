using SecResearch.Domain.Entities;
using SecResearch.Domain.Enums;

namespace SecResearch.Application.Interfaces;

public interface IFilingRepository
{
    Task<IEnumerable<Filing>> GetByCompanyIdAsync(Guid companyId, CancellationToken ct = default);
    Task<Filing?> GetByAccessionNumberAsync(string accessionNumber, CancellationToken ct = default);
    Task<IEnumerable<Filing>> GetPendingFilingsAsync(CancellationToken ct = default);
    Task UpdateStatusAsync(Guid filingId, FilingStatus status, CancellationToken ct = default);
    Task AddAsync(Filing filing, CancellationToken ct = default);
}
