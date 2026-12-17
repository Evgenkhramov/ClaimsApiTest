using ClaimsAPITest.Domain.Claims;

namespace ClaimsAPITest.Domain.Exceptions;

public class InvalidClaimTransitionException(ClaimStatus from, string action)
    : Exception($"Cannot {action} claim in status {from}.");
