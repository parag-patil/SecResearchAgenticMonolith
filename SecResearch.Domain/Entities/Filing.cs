using SecResearch.Domain.Enums;

namespace SecResearch.Domain.Entities;

public class Filing
{
    public Guid Id { get; set; }
    public required Guid CompanyId { get; set; }
    public required string SecAccessionNumber { get; set; }
    public required string FilingType { get; set; }
    public required DateTime FiledDate { get; set; }
    public required FilingStatus Status { get; set; }
}
