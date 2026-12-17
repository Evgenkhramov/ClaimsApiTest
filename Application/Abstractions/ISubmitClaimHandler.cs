using ClaimsAPITest.Application.Claims.Dtos;

namespace ClaimsAPITest.Application.Abstractions;

public interface ISubmitClaimHandler
{
    Task<ClaimDto> SubmitClaim(SubmitClaimRequest request, CancellationToken cancellationToken);
}
