using ClaimsAPITest.Application.Claims.Dtos;
using ClaimsAPITest.Domain.Claims;

namespace ClaimsAPITest.Application.Abstractions;

public interface IClaimQueries
{
    Task<ClaimDto?> GetByIdAsync(Guid id, CancellationToken ct);

    Task<List<ClaimDto>> GetListAsync(ClaimStatus? status, CancellationToken ct, int page = 1, int pageSize = 20);
}
