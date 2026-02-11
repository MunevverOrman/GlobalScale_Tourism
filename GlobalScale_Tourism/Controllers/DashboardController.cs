using GlobalScale_Tourism.Services;
using Microsoft.AspNetCore.Mvc;

public class DashboardController : Controller
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var model = await _dashboardService.BuildDashboardAsync(ct);
        return View(model);
    }
}
