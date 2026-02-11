using GlobalScale_Tourism.Models;
using GlobalScale_Tourism.Repositories;

namespace GlobalScale_Tourism.Services;

public sealed class DashboardService : IDashboardService
{
    private readonly IDashboardRepository _repo;

    public DashboardService(IDashboardRepository repo) => _repo = repo;

    public async Task<DashboardViewModel> BuildDashboardAsync(CancellationToken ct = default)
    {
        var thisYear = DateTime.Now.Year;
        var lastYear = thisYear - 1;

        // Paralel çekim
        var kpisTask = _repo.GetKpisAsync(ct);
        var customersTask = _repo.GetTopCustomersAsync(ct);
        var hotelsTask = _repo.GetTopHotelsAsync(ct);
        var countryTask = _repo.GetRevenueByCountryAsync(ct);
        var accTask = _repo.GetAccommodationTypesAsync(ct);
        var monthlyTask = _repo.GetMonthlyRevenueAsync(lastYear, thisYear, ct);
        var citiesTask = _repo.GetTopCitiesAsync(ct);

        await Task.WhenAll(kpisTask, customersTask, hotelsTask, countryTask, accTask, monthlyTask, citiesTask);

        var k = kpisTask.Result;

        return new DashboardViewModel
        {
            ThisYear = thisYear,
            LastYear = lastYear,

            TotalRevenue = k.TotalRevenueVal.ToString("C0"),
            AvgBookingValue = k.AvgBookingValueVal.ToString("C2"),
            OccupancyRate = Math.Round(k.OccupancyRate, 1),
            TotalReservationCount = k.TotalReservationCount,

            TopCustomers = customersTask.Result,
            TopHotels = hotelsTask.Result,
            RevenueByCountry = countryTask.Result,
            AccommodationTypes = accTask.Result,
            MonthlyRevenue = monthlyTask.Result,
            TopCities = citiesTask.Result
        };
    }
}
