using ClaimsAPITest.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ClaimsAPITest.API.ExceptionHandler;

public class GlobalExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct)
    {
        var (status, title) = ex switch
        {
            NotFoundException => (StatusCodes.Status404NotFound, "Not found"),
            InvalidClaimTransitionException => (StatusCodes.Status409Conflict, "Invalid state transition"),
            DbUpdateConcurrencyException => (StatusCodes.Status409Conflict, "Claim was modified by another user"),
            ArgumentException => (StatusCodes.Status400BadRequest, "Validation error"),
            SqlException { Number: 50001 } => (StatusCodes.Status404NotFound, "Not found"),
            SqlException { Number: 50002 } => (StatusCodes.Status409Conflict, "Invalid state transition"),
            _ => (StatusCodes.Status500InternalServerError, "Server error")
        };

        ctx.Response.StatusCode = status;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = ctx,
            ProblemDetails =
        {
            Status = status,
            Title = title,
            Detail = status == 500 ? null : ex.Message   // текст 500-х наружу не отдаём
        }
        });
    }
}
