namespace ClaimsAPITest.Domain.Exceptions;
public class NotFoundException(string resource, object key)
    : Exception($"{resource} with id '{key}' was not found.");