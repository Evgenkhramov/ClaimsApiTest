namespace ClaimsAPITest.Application.Claims.Dtos
{
    public record SubmitClaimRequest(decimal Amount, string Currency, string PolicyNumber);
}
