using ClaimsAPITest.Domain.Claims;

namespace ClaimsAPITest.Application.Claims.Dtos;

public class ClaimDto
{
    public Guid Id { get; }
    public decimal Amount { get; }
    public string Currency { get; }
    public ClaimStatus Status { get; }
    public Guid EmployeeId { get; }
    public string PolicyNumber { get; }

    public ClaimDto(Guid id, decimal amount, string currency, ClaimStatus status, Guid employeeId, string policyNumber)
    {
        Id = id;
        Amount = amount;
        Currency = currency;
        Status = status;
        EmployeeId = employeeId;
        PolicyNumber = policyNumber;
    }

    public static ClaimDto FromClaim(Claim claim)
    {
        return new ClaimDto(claim.Id, claim.Amount, claim.Currency, claim.Status, claim.EmployeeId, claim.PolicyNumber);
    }
}
