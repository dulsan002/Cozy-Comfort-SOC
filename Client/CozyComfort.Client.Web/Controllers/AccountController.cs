using Microsoft.AspNetCore.Mvc;

namespace CozyComfort.Client.Web.Controllers;

/// <summary>
/// Handles user authentication via session-based role selection.
/// Supports three supply chain roles: Manufacturer, Distributor, and Seller.
/// Each role grants access to a tailored dashboard and feature set.
/// </summary>
public class AccountController : Controller
{
    /// <summary>
    /// Displays the login page. Redirects already-authenticated users to the dashboard.
    /// </summary>
    /// <returns>Login view or redirect to Home/Index if already logged in.</returns>
    public IActionResult Login()
    {
        // If already logged in, redirect to dashboard
        var role = HttpContext.Session.GetString("UserRole");
        if (!string.IsNullOrEmpty(role))
        {
            return RedirectToAction("Index", "Home");
        }
        return View();
    }

    /// <summary>
    /// Processes the login form submission. Validates the selected role
    /// and stores it in the session for role-based access control.
    /// </summary>
    /// <param name="role">The supply chain role selected by the user.</param>
    /// <returns>Redirect to dashboard on success, or back to login on invalid role.</returns>
    [HttpPost]
    public IActionResult Login(string role)
    {
        if (string.IsNullOrEmpty(role) ||
            (role != "Manufacturer" && role != "Distributor" && role != "Seller"))
        {
            TempData["Error"] = "Please select a valid role.";
            return RedirectToAction("Login");
        }

        HttpContext.Session.SetString("UserRole", role);
        TempData["Success"] = $"Welcome! You are logged in as {role}.";
        return RedirectToAction("Index", "Home");
    }

    /// <summary>
    /// Clears the user session and redirects to the login page.
    /// </summary>
    /// <returns>Redirect to login page.</returns>
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        TempData["Success"] = "You have been logged out.";
        return RedirectToAction("Login");
    }
}
