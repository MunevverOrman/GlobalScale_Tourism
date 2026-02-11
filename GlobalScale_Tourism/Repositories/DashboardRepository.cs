using Dapper;
using GlobalScale_Tourism.Context;
using GlobalScale_Tourism.Dtos;
using GlobalScale_Tourism.Models;

namespace GlobalScale_Tourism.Repositories;

public sealed class DashboardRepository : IDashboardRepository
{
    private readonly AppDbContext _context;

    public DashboardRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardKpisDto> GetKpisAsync(CancellationToken ct = default)
    {
        const string sql = @"
            SELECT 
                COALESCE(SUM(CASE WHEN booking_status = 1 THEN total_price ELSE 0 END), 0) AS TotalRevenueVal,
                COALESCE(AVG(CASE WHEN booking_status = 1 THEN total_price END), 0)        AS AvgBookingValueVal,
                (CAST((SELECT COUNT(*) FROM rooms WHERE is_available = 0) AS FLOAT) 
                    / NULLIF((SELECT COUNT(*) FROM rooms), 0) * 100)                       AS OccupancyRate,
                (SELECT COUNT(*) FROM bookings)                                            AS TotalReservationCount
            FROM bookings;";

        using var connection = _context.CreateConnection();

        
        var result = await connection.QueryFirstOrDefaultAsync<dynamic>(sql);

        return new DashboardKpisDto(
            (decimal)(result?.TotalRevenueVal ?? 0m),
            (decimal)(result?.AvgBookingValueVal ?? 0m),
            (double)(result?.OccupancyRate ?? 0d),
            (int)(result?.TotalReservationCount ?? 0)
        );
    }

    public async Task<List<LoyaltyCustomerViewModel>> GetTopCustomersAsync(CancellationToken ct = default)
    {
        const string sql = @"
            SELECT TOP 5 
                c.first_name + ' ' + c.last_name as FullName, 
                COUNT(b.booking_id) as BookingCount,
                CASE 
                    WHEN COUNT(b.booking_id) >= 40 THEN 'DIAMOND'
                    WHEN COUNT(b.booking_id) >= 30 THEN 'PLATINUM'
                    ELSE 'GOLD'
                END as Tier
            FROM customers c
            JOIN bookings b ON c.customer_id = b.customer_id
            GROUP BY c.customer_id, c.first_name, c.last_name
            ORDER BY BookingCount DESC;";

        using var connection = _context.CreateConnection();
        var list = await connection.QueryAsync<LoyaltyCustomerViewModel>(sql);
        return list.ToList();
    }

    public async Task<List<TopHotelViewModel>> GetTopHotelsAsync(CancellationToken ct = default)
    {
        const string sql = @"
            SELECT TOP 10
                h.hotel_name AS HotelName,
                ci.city_name AS Region,
                AVG(CAST(b.total_price AS decimal(18,2))) AS ADR,
                SUM(CAST(b.total_price AS decimal(18,2))) AS RevenueVal,
                CASE 
                    WHEN AVG(CAST(b.total_price AS decimal(18,2))) >= 800 THEN 'PEAK SEASON'
                    ELSE 'OPTIMAL'
                END AS Status
            FROM bookings b
            JOIN rooms r  ON b.room_id = r.room_id
            JOIN hotels h ON r.hotel_id = h.hotel_id
            JOIN cities ci ON h.city_id = ci.city_id
            WHERE b.booking_status = 1
            GROUP BY h.hotel_name, ci.city_name
            ORDER BY RevenueVal DESC;";

        using var connection = _context.CreateConnection();
        var list = await connection.QueryAsync<TopHotelViewModel>(sql);
        return list.ToList();
    }

    public async Task<List<RevenueByCountryVm>> GetRevenueByCountryAsync(CancellationToken ct = default)
    {
        const string sql = @"
            SELECT TOP 7
                UPPER(CASE WHEN c.iso_code = 'UK' THEN 'GB' ELSE c.iso_code END) AS IsoCode,
                c.country_name AS CountryName,
                SUM(b.total_price) AS Revenue
            FROM bookings b
            JOIN rooms r     ON b.room_id = r.room_id
            JOIN hotels h     ON r.hotel_id = h.hotel_id
            JOIN cities ci    ON h.city_id = ci.city_id
            JOIN countries c  ON ci.country_id = c.country_id
            WHERE b.booking_status = 1
            GROUP BY c.iso_code, c.country_name
            ORDER BY Revenue DESC;";

        using var connection = _context.CreateConnection();
        var list = await connection.QueryAsync<RevenueByCountryVm>(sql);
        return list.ToList();
    }

    public async Task<List<AccommodationTypeVm>> GetAccommodationTypesAsync(CancellationToken ct = default)
    {
        const string sql = @"
            WITH TypeStats AS (
                SELECT
                    r.room_type AS TypeName,
                    COUNT(*) AS BookingCount,
                    SUM(b.total_price) AS Revenue
                FROM bookings b
                JOIN rooms r ON b.room_id = r.room_id
                WHERE b.booking_status = 1
                GROUP BY r.room_type
            ),
            Total AS (
                SELECT SUM(BookingCount) AS TotalBookings FROM TypeStats
            )
            SELECT
                t.TypeName,
                t.BookingCount,
                t.Revenue,
                CAST(t.BookingCount * 100.0 / NULLIF(Total.TotalBookings, 0) AS decimal(5,2)) AS Percentage
            FROM TypeStats t
            CROSS JOIN Total
            ORDER BY BookingCount DESC;";

        using var connection = _context.CreateConnection();
        var list = await connection.QueryAsync<AccommodationTypeVm>(sql);
        return list.ToList();
    }

    public async Task<List<MonthlyRevenueVm>> GetMonthlyRevenueAsync(int lastYear, int thisYear, CancellationToken ct = default)
    {
        const string sql = @"
            SELECT
                YEAR(check_in_date) AS [Year],
                MONTH(check_in_date) AS [Month],
                SUM(total_price) AS Revenue
            FROM bookings
            WHERE booking_status = 1
              AND check_in_date >= DATEFROMPARTS(@LastYear, 1, 1)
              AND check_in_date <  DATEFROMPARTS(@ThisYear + 1, 1, 1)
            GROUP BY YEAR(check_in_date), MONTH(check_in_date)
            ORDER BY [Year], [Month];";

        using var connection = _context.CreateConnection();
        var list = await connection.QueryAsync<MonthlyRevenueVm>(sql, new { LastYear = lastYear, ThisYear = thisYear });
        return list.ToList();
    }

    public async Task<List<TopCityVm>> GetTopCitiesAsync(CancellationToken ct = default)
    {
        const string sql = @"
            SELECT TOP 5
                ci.city_name AS CityName,
                c.country_name AS CountryName,
                COUNT(*) AS BookingCount,
                SUM(CAST(b.total_price AS decimal(18,2))) AS Revenue
            FROM bookings b
            JOIN rooms r      ON b.room_id = r.room_id
            JOIN hotels h     ON r.hotel_id = h.hotel_id
            JOIN cities ci    ON h.city_id = ci.city_id
            JOIN countries c  ON ci.country_id = c.country_id
            WHERE b.booking_status = 1
            GROUP BY ci.city_name, c.country_name
            ORDER BY BookingCount DESC;";

        using var connection = _context.CreateConnection();
        var list = await connection.QueryAsync<TopCityVm>(sql);
        return list.ToList();
    }
}