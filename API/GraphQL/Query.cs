using ClaimsAPITest.Application.Abstractions;
using ClaimsAPITest.Infrastructure.Persistence;
using HotChocolate.Authorization;

namespace ClaimsAPITest.API.GraphQL;

public class Query
{
    [Authorize]
    [UsePaging(IncludeTotalCount = true)]
    [UseFiltering]
    [UseSorting]
    public IQueryable<ClaimGql> GetClaims(ClaimsDbContext db, [Service] ICurrentUser user) =>
        db.Claims
          .Where(c => user.IsAdjuster || c.EmployeeId == user.Id)   // та же защита от IDOR, что и в REST
          .Select(c => new ClaimGql
          {
              Id = c.Id,
              EmployeeId = c.EmployeeId,
              PolicyNumber = c.PolicyNumber,
              Amount = c.Amount,
              Currency = c.Currency,
              Status = c.Status,
              CreatedAt = c.CreatedAt
          });
}
