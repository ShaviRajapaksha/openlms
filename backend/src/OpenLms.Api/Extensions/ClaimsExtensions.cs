using System.Security.Claims;
using OpenLms.Application.Common;

namespace OpenLms.Api.Extensions;

public static class ClaimsExtensions
{
    public static CurrentUser ToCurrentUser(this ClaimsPrincipal principal)
    {
        Guid.TryParse(principal.FindFirst("sub")?.Value, out var id);
        return new CurrentUser(id, principal.IsInRole("Admin"));
    }
}