using ClaimsAPITest.Domain.Abstractions;
using ClaimsAPITest.Domain.Claims;
using Microsoft.EntityFrameworkCore;

namespace ClaimsAPITest.Infrastructure.Persistence;

public class ClaimRepository : IClaimRepository
{
    private readonly ClaimsDbContext db;

    public ClaimRepository(ClaimsDbContext db)
    {
        this.db = db;
    }

    public Claim AddClaim(Claim claim)
    {
        db.Claims.Add(claim);
        return claim;
    }

    public async Task<Claim?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return await db.Claims.FirstOrDefaultAsync(c => c.Id == id, ct);
    }
}
