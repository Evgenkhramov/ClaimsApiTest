using ClaimsAPITest.Application.Abstractions;
using ClaimsAPITest.Application.Claims.Dtos;
using ClaimsAPITest.Domain.Abstractions;
using ClaimsAPITest.Domain.Exceptions;

namespace ClaimsAPITest.Application.Claims.RejectClaim;

public class RejectClaimHandler(IClaimRepository claimRepository, IUnitOfWork unitOfWork) : IRejectClaimHandler
{
    public async Task<ClaimDto> RejectClaim(Guid claimId, CancellationToken cancellationToken)
    {
        var claim = await claimRepository.GetByIdAsync(claimId, cancellationToken) 
            ?? throw new NotFoundException("Claim", claimId);

        claim.Reject();

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ClaimDto.FromClaim(claim);
    }
}
