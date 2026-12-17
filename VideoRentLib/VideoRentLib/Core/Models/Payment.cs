using System;

namespace VideoRentLib.Core.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int? ClientId { get; set; }
        public int? CassetteCount { get; set; }
        public DateTime? PaymentDate { get; set; }
        public decimal? Deposit { get; set; }
        public decimal? ServiceCost { get; set; }
        public decimal? AdditionalPay { get; set; }
    }
}
