using ClaimsAPITest.Application.Claims.Dtos;

namespace ClaimsAPITest.Application.Abstractions;

public interface IUnderReviewClaimHandler
{
    Task<ClaimDto> UnderReviewClaim(Guid claimId, CancellationToken cancellationToken);
}
