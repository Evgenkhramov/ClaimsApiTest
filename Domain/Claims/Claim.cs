using ClaimsAPITest.Domain.Exceptions;

namespace ClaimsAPITest.Domain.Claims;

public class Claim
{
    private Claim() { } // For EF Core  
    public Guid Id { get; private set; }
    public Guid EmployeeId { get; private set; }
    public string PolicyNumber { get; private set; } = default!;    
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = default!;
    public ClaimStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public byte[] RowVersion { get; private set; } = default!;

    public void Approve()
    {
        if (Status != ClaimStatus.UnderReview)
            throw new InvalidClaimTransitionException(Status, "approve");
        Status = ClaimStatus.Approved;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reject()
    {
        if (Status != ClaimStatus.UnderReview)
            throw new InvalidClaimTransitionException(Status, "reject");
        Status = ClaimStatus.Rejected;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsPaid()
    {
        if (Status != ClaimStatus.Approved)
            throw new InvalidClaimTransitionException(Status, "mark as paid");
        Status = ClaimStatus.Paid;
        UpdatedAt = DateTime.UtcNow;
    }

    public void StartReview()
    {
        if (Status != ClaimStatus.Submitted)
            throw new InvalidClaimTransitionException(Status, "start review");
        Status = ClaimStatus.UnderReview;
        UpdatedAt = DateTime.UtcNow;
    }

    public static Claim Submit(decimal amount, string currency, Guid employeeId, string policyNumber)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive");
        if (string.IsNullOrWhiteSpace(currency)) throw new ArgumentException("Currency must be provided", nameof(currency));
        if (employeeId == Guid.Empty) throw new ArgumentException("EmployeeId must be provided", nameof(employeeId));
        if (string.IsNullOrWhiteSpace(policyNumber)) throw new ArgumentException("PolicyNumber must be provided", nameof(policyNumber));
        return new Claim
        {
            Id = Guid.NewGuid(),
            EmployeeId = employeeId,
            PolicyNumber = policyNumber,
            Amount = amount,
            Currency = currency,
            Status = ClaimStatus.Submitted,
            CreatedAt = DateTime.UtcNow
        };
    }
}
