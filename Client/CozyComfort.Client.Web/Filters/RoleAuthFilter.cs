using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CozyComfort.Client.Web.Filters;

/// <summary>
/// Action filter that enforces role-based access control using session.
/// Redirects unauthenticated users to the login page.
/// Optionally restricts access to specific roles.
/// </summary>
public class RoleAuthFilter : ActionFilterAttribute
{
    private readonly string[] _allowedRoles;

    /// <summary>
    /// Creates a filter that requires login.
    /// If roles are specified, only those roles can access the action.
    /// </summary>
    public RoleAuthFilter(params string[] allowedRoles)
    {
        _allowedRoles = allowedRoles;
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var session = context.HttpContext.Session;
        var role = session.GetString("UserRole");

        // Not logged in -> redirect to login
        if (string.IsNullOrEmpty(role))
        {
            context.Result = new RedirectToActionResult("Login", "Account", null);
            return;
        }

        // If specific roles required, check membership
        if (_allowedRoles.Length > 0 && !_allowedRoles.Contains(role))
        {
            context.HttpContext.Items["AccessDenied"] = true;
            context.Result = new RedirectToActionResult("Index", "Home", null);
            return;
        }

        base.OnActionExecuting(context);
    }
}
