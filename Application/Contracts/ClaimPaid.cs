namespace ClaimsAPITest.Application.Contracts;

public record ClaimPaid(Guid ClaimId, Guid PaymentId, DateTime PaidAt);
