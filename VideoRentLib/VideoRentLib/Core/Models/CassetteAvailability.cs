namespace VideoRentLib.Core.Models
{
    public class CassetteAvailability
    {
        public int MovieId { get; set; }
        public string MovieTitle { get; set; }

        public int CassetteNumber { get; set; }

        public int? TotalCopies { get; set; }
        public int? AvailableCopies { get; set; }

        public decimal? DepositAmount { get; set; }
        public decimal? DailyRentalPrice { get; set; }

        public string AvailabilityStatus { get; set; }
    }
}