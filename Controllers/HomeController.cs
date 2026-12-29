using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ApiGames.Models;

namespace ApiGames.Controllers;

public class HomeController : Controller
{
    public async Task<IActionResult> Index(
        [FromServices] Services.CheapSharkService cheapSharkService,
        [FromQuery] int pageNumber = 0,
        [FromQuery] string? searchTerm = null,
        CancellationToken cancellationToken = default)
    {
        var deals = await cheapSharkService.GetDealsAsync(pageNumber, searchTerm, cancellationToken);
        return View(deals);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }


    [HttpGet("/deals")]
    public async Task<IActionResult> GetDeals(
        [FromServices] Services.CheapSharkService cheapSharkService,
        [FromQuery] int pageNumber = 0,
        [FromQuery] string? searchTerm = null,
        CancellationToken cancellationToken = default
        )
    {
        var deals = await cheapSharkService.GetDealsAsync(pageNumber, searchTerm, cancellationToken);
        return View("Index", deals);
    }
}
