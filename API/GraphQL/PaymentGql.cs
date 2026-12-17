namespace ClaimsAPITest.API.GraphQL;

public class PaymentGql
{
    public Guid Id { get; init; }
    public decimal Amount { get; init; }
    public string Currency { get; init; } = default!;
    public DateTime CreatedAt { get; init; }
}
