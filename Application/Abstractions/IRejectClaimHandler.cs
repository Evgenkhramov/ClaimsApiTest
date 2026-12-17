using ClaimsAPITest.Application.Claims.Dtos;

namespace ClaimsAPITest.Application.Abstractions;

public interface IRejectClaimHandler
{
    Task<ClaimDto> RejectClaim(Guid claimId, CancellationToken cancellationToken);
}
