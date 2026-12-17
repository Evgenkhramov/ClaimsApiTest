using ClaimsAPITest.Application.Abstractions;
using ClaimsAPITest.Application.Claims.Dtos;
using ClaimsAPITest.Domain.Abstractions;
using ClaimsAPITest.Domain.Exceptions;

namespace ClaimsAPITest.Application.Claims.UnderReviewClaim;

public class UnderReviewClaimHandler(IClaimRepository claimRepository, IUnitOfWork unitOfWork) : IUnderReviewClaimHandler
{
    public async Task<ClaimDto> UnderReviewClaim(Guid claimId, CancellationToken cancellationToken)
    {
        var claim = await claimRepository.GetByIdAsync(claimId, cancellationToken)
            ?? throw new NotFoundException("Claim", claimId);

        claim.StartReview();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ClaimDto.FromClaim(claim);
    }
}
