using ClaimsAPITest.Application.Abstractions;
using ClaimsAPITest.Application.Claims.Dtos;
using ClaimsAPITest.Application.Contracts;
using ClaimsAPITest.Domain.Abstractions;
using ClaimsAPITest.Domain.Exceptions;
using MassTransit;

namespace ClaimsAPITest.Application.Claims.ApproveClaim;

public class ApproveClaimHandler(IClaimRepository claimRepo, IUnitOfWork unitOfWork, IPublishEndpoint publisher) : IApproveClaimHandler
{
    public async Task<ClaimDto> ApproveClaim(Guid claimId, CancellationToken cancellationToken)
    {
        var claim = await claimRepo.GetByIdAsync(claimId, cancellationToken) 
            ?? throw new NotFoundException("Claim", claimId);

        claim.Approve();

        await publisher.Publish(new ClaimApproved(claim.Id, claim.EmployeeId, claim.Amount, claim.Currency, DateTime.UtcNow), cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ClaimDto.FromClaim(claim);
    }
}
