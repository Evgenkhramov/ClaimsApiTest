using ClaimsAPITest.Application.Abstractions;
using ClaimsAPITest.Application.Claims.Dtos;
using ClaimsAPITest.Domain.Abstractions;
using ClaimsAPITest.Domain.Claims;

namespace ClaimsAPITest.Application.Claims.SubmitClaim;

public class SubmitClaimHandler(IClaimRepository claimRepository, IUnitOfWork unitOfWork, ICurrentUser currentUser) : ISubmitClaimHandler
{
    public async Task<ClaimDto> SubmitClaim(SubmitClaimRequest request, CancellationToken cancellationToken)
    {
        var claim = Claim.Submit(request.Amount, request.Currency, currentUser.Id, request.PolicyNumber);

        var savedClaim = claimRepository.AddClaim(claim);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ClaimDto.FromClaim(savedClaim);
    }
}
