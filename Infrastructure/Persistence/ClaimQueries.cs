using ClaimsAPITest.Application.Abstractions;
using ClaimsAPITest.Application.Claims.Dtos;
using ClaimsAPITest.Domain.Claims;
using Microsoft.EntityFrameworkCore;

namespace ClaimsAPITest.Infrastructure.Persistence;

public class ClaimQueries(ClaimsDbContext db, ICurrentUser currentUser) : IClaimQueries
{
    public async Task<ClaimDto?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return await db.Claims.Where(c => c.Id == id && (currentUser.IsAdjuster || c.EmployeeId == currentUser.Id))
            .Select(c => new ClaimDto(c.Id, c.Amount, c.Currency, c.Status, c.EmployeeId, c.PolicyNumber))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<List<ClaimDto>> GetListAsync(ClaimStatus? status, CancellationToken ct, int page = 1, int pageSize = 20)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        return await db.Claims
         .Where(c => (status == null || c.Status == status) && (currentUser.IsAdjuster || c.EmployeeId == currentUser.Id))
         .OrderByDescending(c => c.CreatedAt)
         .Skip((page - 1) * pageSize)
         .Take(pageSize)
         .Select(c => new ClaimDto(c.Id, c.Amount, c.Currency, c.Status, c.EmployeeId, c.PolicyNumber))
         .ToListAsync(ct);
    }
}