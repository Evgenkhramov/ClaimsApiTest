namespace ClaimsAPITest.Application.Abstractions;

public interface ICurrentUser
{
    Guid Id { get; }
    bool IsAdjuster { get; }
}
