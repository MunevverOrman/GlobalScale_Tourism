
namespace GlobalScale_Tourism.Models
{
    public class DashboardViewModel
    {

        public string TotalRevenue { get; set; } = "$0";
        public string AvgBookingValue { get; set; } = "$0";
        public double OccupancyRate { get; set; } = 0;

        public int TotalReservationCount { get; set; } = 0;
        public int TotalBookings { get; set; } = 0;

        public List<TopHotelViewModel> TopHotels { get; set; } = new();
        public List<LoyaltyCustomerViewModel> TopCustomers { get; set; } = new();

        public List<RevenueByCountryVm> RevenueByCountry { get; set; } = new();


        public List<AccommodationTypeVm> AccommodationTypes { get; set; } = new();


        public int ThisYear { get; set; } = DateTime.Now.Year;
        public int LastYear { get; set; } = DateTime.Now.Year - 1;
        public List<MonthlyRevenueVm> MonthlyRevenue { get; set; } = new();

        public List<TopCityVm> TopCities { get; set; } = new();
    }

    public class TopHotelViewModel
    {
        public string HotelName { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;

        public decimal ADR { get; set; } = 0m;

        public decimal RevenueVal { get; set; } = 0m;

        public string Status { get; set; } = "OPTIMAL";
    }

    public class LoyaltyCustomerViewModel
    {
        public string FullName { get; set; } = string.Empty;
        public int BookingCount { get; set; } = 0;
        public string Tier { get; set; } = "GOLD";
        public string ImageUrl { get; set; } = string.Empty;
    }

    public class RevenueByCountryVm
    {
        public string IsoCode { get; set; } = "";
        public string CountryName { get; set; } = "";
        public decimal Revenue { get; set; }
    }


    public class AccommodationTypeVm
    {
        public string TypeName { get; set; } = "";
        public int BookingCount { get; set; }
        public decimal Revenue { get; set; }
        public decimal Percentage { get; set; }
    }

   
    public class MonthlyRevenueVm
    {
        public int Year { get; set; }      
        public int Month { get; set; }    
        public decimal Revenue { get; set; }
    }

   
    public class TopCityVm
    {
        public string CityName { get; set; } = "";
        public string CountryName { get; set; } = "";
        public int BookingCount { get; set; }
        public decimal Revenue { get; set; }
    }
}
