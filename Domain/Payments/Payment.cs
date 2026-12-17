namespace ClaimsAPITest.Domain.Payments;

public class Payment
{
    private Payment() { }
    public Guid Id { get; private set; }
    public Guid ClaimId { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = default!;
    public DateTime CreatedAt { get; private set; }

    public static Payment CreateFor(Guid claimId, decimal amount, string currency) => new()
    {
        Id = Guid.NewGuid(),
        ClaimId = claimId,
        Amount = amount,
        Currency = currency,
        CreatedAt = DateTime.UtcNow
    };
}
