using ClaimsAPITest.Application.Contracts;
using ClaimsAPITest.Domain.Payments;
using ClaimsAPITest.Infrastructure.Persistence;
using MassTransit;

public class ClaimApprovedConsumer(ClaimsDbContext db,ILogger<ClaimApprovedConsumer> logger) : IConsumer<ClaimApproved>
{
    public async Task Consume(ConsumeContext<ClaimApproved> context)
    {
        var m = context.Message;

        logger.LogInformation("Creating payment for claim {ClaimId}: {Amount} {Currency} (MessageId {MessageId})",
            m.ClaimId, m.Amount, m.Currency, context.MessageId);
        
        db.Payments.Add(Payment.CreateFor(m.ClaimId, m.Amount, m.Currency));

        await db.SaveChangesAsync(context.CancellationToken);
    }
}