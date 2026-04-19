using Microsoft.EntityFrameworkCore;
using SecResearch.Application.Interfaces;
using SecResearch.Domain.Entities;
using SecResearch.Domain.Enums;
using SecResearch.Infrastructure.Data;

namespace SecResearch.Infrastructure.Repositories;

public class FilingRepository(ApplicationDbContext dbContext) : IFilingRepository
{
    public async Task<IEnumerable<Filing>> GetByCompanyIdAsync(Guid companyId, CancellationToken ct = default)
    {
        return await dbContext.Filings
            .Where(f => f.CompanyId == companyId)
            .ToListAsync(ct);
    }

    public async Task<Filing?> GetByAccessionNumberAsync(string accessionNumber, CancellationToken ct = default)
    {
        return await dbContext.Filings
            .FirstOrDefaultAsync(f => f.SecAccessionNumber == accessionNumber, ct);
    }

    public async Task<IEnumerable<Filing>> GetPendingFilingsAsync(CancellationToken ct = default)
    {
        return await dbContext.Filings
            .Where(f => f.Status == FilingStatus.Pending)
            .ToListAsync(ct);
    }

    public async Task UpdateStatusAsync(Guid filingId, FilingStatus status, CancellationToken ct = default)
    {
        var filing = await dbContext.Filings.FindAsync(new object[] { filingId }, ct);
        if (filing != null)
        {
            filing.Status = status;
            await dbContext.SaveChangesAsync(ct);
        }
    }

    public async Task AddAsync(Filing filing, CancellationToken ct = default)
    {
        await dbContext.Filings.AddAsync(filing, ct);
        await dbContext.SaveChangesAsync(ct);
    }
}
