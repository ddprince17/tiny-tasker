using Microsoft.AspNetCore.Mvc;

namespace TinyTasker.Web.Controllers;

/// <summary>
/// Serves the SPA host page.
/// </summary>
public sealed class HomeController : Controller
{
    /// <summary>
    /// Renders the main dashboard page.
    /// </summary>
    /// <returns>The dashboard view.</returns>
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
}
