using System.Data;
using ClaimsAPITest.Application.Abstractions;
using ClaimsAPITest.Application.Contracts;
using ClaimsAPITest.Infrastructure.Persistence;
using MassTransit;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ClaimsAPITest.Application.Claims.PayClaim;
public class PayClaimHandler(ClaimsDbContext db, IPublishEndpoint publisher) : IPayClaimHandler
{
    public async Task<Guid> PayClaim(Guid claimId, CancellationToken ct)
    {
        var strategy = db.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async () =>
        {
            await using var tx = await db.Database.BeginTransactionAsync(ct);

            var paymentIdParam = new SqlParameter("@PaymentId", SqlDbType.UniqueIdentifier)
            {
                Direction = ParameterDirection.Output
            };

            await db.Database.ExecuteSqlRawAsync(
                "EXEC dbo.usp_PayClaim @ClaimId = @ClaimId, @PaymentId = @PaymentId OUTPUT",
                [new SqlParameter("@ClaimId", claimId), paymentIdParam],
                ct);

            var paymentId = (Guid)paymentIdParam.Value;

            await publisher.Publish(new ClaimPaid(claimId, paymentId, DateTime.UtcNow), ct);
            await db.SaveChangesAsync(ct);   // OutboxMessage — в той же транзакции
            await tx.CommitAsync(ct);

            return paymentId;
        });
    }
}