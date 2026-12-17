using ClaimsAPITest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ClaimsAPITest.API.GraphQL;

public class PaymentByClaimIdDataLoader : BatchDataLoader<Guid, PaymentGql?>
{
    private readonly IDbContextFactory<ClaimsDbContext> _factory;

    public PaymentByClaimIdDataLoader(
        IDbContextFactory<ClaimsDbContext> factory,
        IBatchScheduler batchScheduler,
        DataLoaderOptions options)
        : base(batchScheduler, options)
    {
        _factory = factory;
    }

    protected override async Task<IReadOnlyDictionary<Guid, PaymentGql?>> LoadBatchAsync(
        IReadOnlyList<Guid> claimIds, CancellationToken ct)
    {
        await using var db = await _factory.CreateDbContextAsync(ct);
        return await db.Payments
            .Where(p => claimIds.Contains(p.ClaimId))      // ОДИН запрос: WHERE ClaimId IN (...)
            .ToDictionaryAsync(
                p => p.ClaimId,
                p => (PaymentGql?)new PaymentGql { Id = p.Id, Amount = p.Amount, Currency = p.Currency, CreatedAt = p.CreatedAt },
                ct);
    }
}
