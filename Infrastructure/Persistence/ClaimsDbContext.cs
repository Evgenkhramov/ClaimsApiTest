using ClaimsAPITest.Domain.Abstractions;
using ClaimsAPITest.Domain.Claims;
using ClaimsAPITest.Domain.Payments;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace ClaimsAPITest.Infrastructure.Persistence;

public class ClaimsDbContext(DbContextOptions<ClaimsDbContext> options) : DbContext(options), IUnitOfWork

{
    public DbSet<Claim> Claims => Set<Claim>();
    public DbSet<Payment> Payments => Set<Payment>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Claim>(b =>
        {
            b.HasKey(c => c.Id);
            b.Property(c => c.Amount).HasPrecision(18, 3);// precision of currency values
            b.Property(c => c.Status).HasConversion<string>().HasMaxLength(32);// we are using string value for Enum and also max length 32
            b.Property(c => c.RowVersion).IsRowVersion();// We are using it for optimistic concurrency control, so we need to mark it as a row version
            b.Property(c => c.Currency).HasMaxLength(3);// we are using ISO 4217 currency codes, so max length is 3
            b.Property(c => c.PolicyNumber).HasMaxLength(50);
            b.HasIndex(c => new { c.EmployeeId, c.Status, c.CreatedAt })
                 .IsDescending(false, false, true)
                 .IncludeProperties(c => new { c.Amount, c.Currency });
        });

        modelBuilder.Entity<Payment>(b =>
        {
            b.HasKey(p => p.Id);
            b.Property(p => p.Amount).HasPrecision(18, 3);
            b.Property(p => p.Currency).HasMaxLength(3);
            b.HasIndex(p => p.ClaimId).IsUnique();   // бизнес-идемпотентность: одна выплата на претензию
        });

        modelBuilder.AddInboxStateEntity();
        modelBuilder.AddOutboxMessageEntity();
        modelBuilder.AddOutboxStateEntity();
    }
}
