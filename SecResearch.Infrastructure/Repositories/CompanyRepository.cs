using Microsoft.EntityFrameworkCore;
using SecResearch.Application.Interfaces;
using SecResearch.Domain.Entities;
using SecResearch.Infrastructure.Data;

namespace SecResearch.Infrastructure.Repositories;

public class CompanyRepository(ApplicationDbContext dbContext) : ICompanyRepository
{
    public async Task<Company?> GetByTickerAsync(string ticker, CancellationToken ct = default)
    {
        return await dbContext.Companies
            .FirstOrDefaultAsync(c => c.Ticker == ticker, ct);
    }

    public async Task<IEnumerable<Company>> GetAllAsync(CancellationToken ct = default)
    {
        return await dbContext.Companies.ToListAsync(ct);
    }

    public async Task AddAsync(Company company, CancellationToken ct = default)
    {
        await dbContext.Companies.AddAsync(company, ct);
        await dbContext.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Company company, CancellationToken ct = default)
    {
        dbContext.Companies.Update(company);
        await dbContext.SaveChangesAsync(ct);
    }
}
