using SecResearch.Application.Interfaces;
using SecResearch.Domain.Entities;
using SecResearch.Domain.Enums;
using System.Text;

namespace SecResearch.Infrastructure.Clients;

public class EdgarClient : IEdgarClient
{
    private readonly HttpClient _httpClient;

    public EdgarClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<byte[]> FetchFilingContentAsync(string accessionNumber, CancellationToken ct = default)
    {
        // For now, this is a placeholder implementation.
        // Real implementation will call the SEC EDGAR API.
        await Task.Delay(100, ct);
        return Encoding.UTF8.GetBytes("Placeholder content for accession number: " + accessionNumber);
    }

    public async Task<IEnumerable<Filing>> GetFilingsForTickerAsync(string ticker, CancellationToken ct = default)
    {
        // For now, this is a placeholder implementation.
        // Real implementation will call the SEC EDGAR API.
        await Task.Delay(100, ct);
        return [
            new Filing { Id = Guid.NewGuid(), CompanyId = Guid.NewGuid(), SecAccessionNumber = "0001018724-23-000001", FilingType = "10-K", FiledDate = new DateTime(2023, 1, 1), Status = FilingStatus.Completed },
            new Filing { Id = Guid.NewGuid(), CompanyId = Guid.NewGuid(), SecAccessionNumber = "0001018724-24-000002", FilingType = "10-Q", FiledDate = new DateTime(2024, 1, 1), Status = FilingStatus.Completed },
            new Filing { Id = Guid.NewGuid(), CompanyId = Guid.NewGuid(), SecAccessionNumber = "0001018724-22-000003", FilingType = "10-K", FiledDate = new DateTime(2022, 1, 1), Status = FilingStatus.Completed }
        ];
    }
}
