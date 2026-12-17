using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClaimsAPITest.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddUspPayClaim : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE dbo.usp_PayClaim
    @ClaimId   UNIQUEIDENTIFIER,
    @PaymentId UNIQUEIDENTIFIER OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRAN;

        DECLARE @Status NVARCHAR(32), @Amount DECIMAL(18,3), @Currency NVARCHAR(3);

        SELECT @Status = Status, @Amount = Amount, @Currency = Currency
        FROM Claims WITH (UPDLOCK, ROWLOCK)
        WHERE Id = @ClaimId;

        IF @Status IS NULL
            THROW 50001, 'Claim not found', 1;
        
        IF @Status != 'Approved'
        BEGIN
            DECLARE @msg NVARCHAR(200) = CONCAT('Cannot pay claim in status ', @Status);
            THROW 50002, @msg, 1;
        END


        
        SET @PaymentId = NEWID();
        INSERT INTO dbo.Payments (Id,ClaimId, Amount, Currency, CreatedAt)
                VALUES (@PaymentId, @ClaimId, @Amount, @Currency, SYSUTCDATETIME());
        
        UPDATE dbo.Claims
            SET 
                Status = 'Paid',
                UpdatedAt = SYSUTCDATETIME()
            WHERE Id = @ClaimId;

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;   -- пробросить исходную ошибку вызывающему
    END CATCH
END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.usp_PayClaim;");
        }
    }
}
