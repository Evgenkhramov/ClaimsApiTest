
namespace ClaimsAPITest.Application.Contracts;

public record ClaimApproved(Guid ClaimId, Guid EmployeeId, decimal Amount, string Currency, DateTime ApprovedAt);