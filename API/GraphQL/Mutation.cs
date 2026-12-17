using ClaimsAPITest.Application.Abstractions;
using ClaimsAPITest.Application.Claims.Dtos;
using HotChocolate.Authorization;

namespace ClaimsAPITest.API.GraphQL;

public class Mutation
{
    [Authorize(Policy = "Adjuster")]
    public Task<ClaimDto> ApproveClaimAsync(
    Guid id,
    [Service] IApproveClaimHandler handler,
    CancellationToken ct)
    => handler.ApproveClaim(id, ct);
}
