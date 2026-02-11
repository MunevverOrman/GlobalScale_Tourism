using GlobalScale_Tourism.Models;

namespace GlobalScale_Tourism.Services;

public interface IDashboardService
{
    Task<DashboardViewModel> BuildDashboardAsync(CancellationToken ct = default);
}
