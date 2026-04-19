namespace SecResearch.Domain.Interfaces;

using SecResearch.Domain.Entities;

public interface IReportRepository
{
    Task<Report?> GetByFilingIdAsync(Guid filingId, CancellationToken ct = default);
    Task AddAsync(Report report, CancellationToken ct = default);
    Task<IEnumerable<Report>> GetByFilingIdsAsync(IEnumerable<Guid> filingIds, CancellationToken ct = default);
}
