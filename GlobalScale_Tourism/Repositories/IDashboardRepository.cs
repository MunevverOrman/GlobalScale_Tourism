using GlobalScale_Tourism.Dtos;
using GlobalScale_Tourism.Models;

namespace GlobalScale_Tourism.Repositories;

public interface IDashboardRepository
{
    Task<DashboardKpisDto> GetKpisAsync(CancellationToken ct = default);

    Task<List<LoyaltyCustomerViewModel>> GetTopCustomersAsync(CancellationToken ct = default);

    Task<List<TopHotelViewModel>> GetTopHotelsAsync(CancellationToken ct = default);

    Task<List<RevenueByCountryVm>> GetRevenueByCountryAsync(CancellationToken ct = default);

    Task<List<AccommodationTypeVm>> GetAccommodationTypesAsync(CancellationToken ct = default);

    Task<List<MonthlyRevenueVm>> GetMonthlyRevenueAsync(int lastYear, int thisYear, CancellationToken ct = default);

    Task<List<TopCityVm>> GetTopCitiesAsync(CancellationToken ct = default);
}
