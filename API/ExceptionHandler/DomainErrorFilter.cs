using ClaimsAPITest.Domain.Exceptions;
using HotChocolate.Execution;
using Microsoft.EntityFrameworkCore;

namespace ClaimsAPITest.API.ExceptionHandler;

public class DomainErrorFilter : IErrorFilter
{
    public IError OnError(IError error) => error.Exception switch
    {
        NotFoundException e => Clean(error, e.Message, "NOT_FOUND"),
        InvalidClaimTransitionException e => Clean(error, e.Message, "INVALID_TRANSITION"),
        DbUpdateConcurrencyException => Clean(error, "Claim was modified by another user", "CONCURRENCY_CONFLICT"),
        _ => error
    };

    private static IError Clean(IError original, string message, string code) =>
    ErrorBuilder.New()
        .SetMessage(message)
        .SetCode(code)
        .SetPath(original.Path)   // сохранить, к какому полю относится ошибка
        .Build();

}
