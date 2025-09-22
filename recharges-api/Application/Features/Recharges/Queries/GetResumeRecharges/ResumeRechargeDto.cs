namespace recharges_api.Application.Features.Recharges.Queries.GetResumeRecharges;

public record ResumeRechargeDto(int OperatorId, string OperatorName, decimal TotalAmount, int TotalRecharges);
