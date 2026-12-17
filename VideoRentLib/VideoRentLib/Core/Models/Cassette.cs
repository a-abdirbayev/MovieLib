namespace VideoRentLib.Core.Models
{
    public class Cassette
    {
        public int CassetteNumber { get; set; }
        public decimal? DepositAmount { get; set; }
        public decimal? Drp { get; set; }
        public int? TotalCopies { get; set; }
        public int? AvailableCopies { get; set; }
    }
}
