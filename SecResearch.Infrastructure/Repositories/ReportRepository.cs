using Microsoft.EntityFrameworkCore;
using SecResearch.Application.Interfaces;
using SecResearch.Domain.Entities;
using SecResearch.Infrastructure.Data;
using Pgvector;

namespace SecResearch.Infrastructure.Repositories;

public class ReportRepository(ApplicationDbContext dbContext) : IReportRepository
{
    public async Task<Report?> GetByFilingIdAsync(Guid filingId, CancellationToken ct = default)
    {
        return await dbContext.Reports
            .FirstOrDefaultAsync(r => r.FilingId == filingId, ct);
    }

    public async Task AddAsync(Report report, CancellationToken ct = default)
    {
        await dbContext.Reports.AddAsync(report, ct);
        await dbContext.SaveChangesAsync(ct);
    }

    public async Task<IEnumerable<Report>> GetByFilingIdsAsync(IEnumerable<Guid> filingIds, CancellationToken ct = default)
    {
        return await dbContext.Reports
            .Where(r => filingIds.Contains(r.FilingId))
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<Report>> GetTopRelevantReportsAsync(float[] embedding, int limit, CancellationToken ct = default)
    {
        var vector = new Vector(embedding);
        return await dbContext.Reports
            .FromSqlInterpolated($"SELECT * FROM \"Reports\" ORDER BY \"Embedding\" <-> {vector} LIMIT {limit}")
            .ToListAsync(ct);
    }
}
