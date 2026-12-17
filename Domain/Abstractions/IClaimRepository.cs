using ClaimsAPITest.Domain.Claims;

namespace ClaimsAPITest.Domain.Abstractions;

public interface IClaimRepository
{
    Task<Claim?> GetByIdAsync(Guid id, CancellationToken ct);
    Claim AddClaim(Claim claim);
}
