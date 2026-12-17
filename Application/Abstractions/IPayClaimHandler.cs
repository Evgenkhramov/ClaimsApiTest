namespace ClaimsAPITest.Application.Abstractions;

public interface IPayClaimHandler
{
    Task<Guid> PayClaim(Guid claimId, CancellationToken ct);
}
