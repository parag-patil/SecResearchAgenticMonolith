namespace SecResearch.Application.Interfaces;

using SecResearch.Domain.Entities;

public interface IEdgarClient
{
    Task<byte[]> FetchFilingContentAsync(string accessionNumber, CancellationToken ct = default);
    Task<IEnumerable<Filing>> GetFilingsForTickerAsync(string ticker, CancellationToken ct = default);
}
