using Microsoft.AspNetCore.Mvc;
using YusufPortfolio.Services;

namespace YusufPortfolio.Controllers;

public class HomeController : Controller
{
    private readonly IPortfolioService _portfolioService;
    private readonly ILogger<HomeController> _logger;

    public HomeController(IPortfolioService portfolioService, ILogger<HomeController> logger)
    {
        _portfolioService = portfolioService;
        _logger = logger;
    }

    [ResponseCache(Duration = 300, Location = ResponseCacheLocation.Any)]
    public async Task<IActionResult> Index()
    {
        var model = await _portfolioService.GetHomeViewModelAsync();
        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
}
