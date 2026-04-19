namespace SecResearch.Application.Dtos.Filing;

public record FilingDto(Guid Id, Guid CompanyId, string SecAccessionNumber, string FilingType, DateTime FiledDate);

public record CreateFilingRequest(Guid CompanyId, string SecAccessionNumber, string FilingType, DateTime FiledDate);
