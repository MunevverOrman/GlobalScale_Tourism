namespace GlobalScale_Tourism.Dtos;

public sealed record DashboardKpisDto(decimal TotalRevenueVal,
                                      decimal AvgBookingValueVal,
                                      double OccupancyRate,
                                      int TotalReservationCount
);