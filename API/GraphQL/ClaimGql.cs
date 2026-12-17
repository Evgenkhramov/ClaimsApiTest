using ClaimsAPITest.Domain.Claims;

namespace ClaimsAPITest.API.GraphQL;

public class ClaimGql
{
    public Guid Id { get; init; }
    public Guid EmployeeId { get; init; }
    public string PolicyNumber { get; init; } = default!;
    public decimal Amount { get; init; }
    public string Currency { get; init; } = default!;
    public ClaimStatus Status { get; init; }
    public DateTime CreatedAt { get; init; }

    public Task<PaymentGql?> GetPaymentAsync(PaymentByClaimIdDataLoader loader, CancellationToken ct)
    => loader.LoadAsync(Id, ct);
}
