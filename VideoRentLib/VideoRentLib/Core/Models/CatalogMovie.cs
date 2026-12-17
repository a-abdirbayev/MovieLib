using System;

namespace VideoRentLib.Core.Models
{
    public class CatalogMovie
    {
        public int MovieId { get; set; }
        public string Title { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public string Genre { get; set; }
        public string Director { get; set; }
        public string Country { get; set; }
        public int? Length { get; set; }
    }
}