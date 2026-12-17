using System;

namespace VideoRentLib.Core.Models
{
    public class CassetteRental
    {
        public int? CassetteNumber { get; set; }
        public int? ClientId { get; set; }
        public DateTime? RentalDate { get; set; }
        public int? RentId { get; set; }
        public DateTime? ReturnDate { get; set; }
        public int RentalDurationDays { get; set; }
    }
}
