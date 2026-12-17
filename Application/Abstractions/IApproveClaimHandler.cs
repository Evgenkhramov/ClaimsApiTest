using ClaimsAPITest.Application.Claims.Dtos;

namespace ClaimsAPITest.Application.Abstractions;

public interface IApproveClaimHandler
{
    Task<ClaimDto> ApproveClaim(Guid claimId, CancellationToken cancellationToken);
}
