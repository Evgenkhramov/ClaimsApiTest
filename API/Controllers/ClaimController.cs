using System.Security.Claims;
using ClaimsAPITest.Application.Abstractions;
using ClaimsAPITest.Application.Claims.Dtos;
using ClaimsAPITest.Domain.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClaimsAPITest.API.Controllers;

[Authorize]
[ApiController]
[Route("claims")]
public class ClaimController : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<ClaimDto>> Get(
        [FromServices] IClaimQueries claimQueries, CancellationToken token, ClaimStatus? status = null, int page = 1, int pageSize = 20)
    {
        return await claimQueries.GetListAsync(status, token, page, pageSize);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ClaimDto?>> GetById(Guid id, [FromServices] IClaimQueries claimQueries, CancellationToken token)
    {
        return await claimQueries.GetByIdAsync(id, token) is { } c ? Ok(c) : NotFound();
    }

    [Authorize(Policy = "Adjuster")]
    [HttpPost]
    [Route("{id:guid}/approve")]
    public async Task<ClaimDto> ApproveClaim(Guid id, [FromServices] IApproveClaimHandler approveClaimHandler, CancellationToken token)
    {
        return await approveClaimHandler.ApproveClaim(id, token);
    }

    [Authorize(Policy = "Adjuster")]
    [HttpPost]
    [Route("{id:guid}/reject")]
    public async Task<ClaimDto> RejectClaim(Guid id, [FromServices] IRejectClaimHandler rejectClaimHandler, CancellationToken token)
    {
        return await rejectClaimHandler.RejectClaim(id, token);
    }

    [Authorize(Policy = "Employee")]
    [HttpPost]
    [Route("submit")]
    public async Task<IActionResult> Submit(SubmitClaimRequest req, [FromServices] ISubmitClaimHandler handler, CancellationToken ct)
    {
        var claim = await handler.SubmitClaim(req, ct);
        return CreatedAtAction(nameof(GetById), new { id = claim.Id }, claim);   // 201 + Location
    }

    [Authorize(Policy = "Adjuster")]
    [HttpPost]
    [Route("{id:guid}/start-review")]
    public Task<ClaimDto> StartReview(Guid id, [FromServices] IUnderReviewClaimHandler handler, CancellationToken ct)
        => handler.UnderReviewClaim(id, ct);

    [HttpPost("{id:guid}/pay")]
    [Authorize(Policy = "Adjuster")]
    public async Task<IActionResult> Pay(Guid id, [FromServices] IPayClaimHandler handler, CancellationToken ct)
    => Ok(new { paymentId = await handler.PayClaim(id, ct) });
}

