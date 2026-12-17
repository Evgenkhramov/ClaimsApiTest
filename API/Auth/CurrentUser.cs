using System.Security.Claims;
using ClaimsAPITest.Application.Abstractions;

namespace ClaimsAPITest.API.Auth;

public class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal User => accessor.HttpContext!.User;
    public Guid Id => Guid.Parse(User.FindFirstValue("sub")!);
    public bool IsAdjuster => User.IsInRole("adjuster");
}
