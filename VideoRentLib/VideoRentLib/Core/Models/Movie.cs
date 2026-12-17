using System;

namespace VideoRentLib.Core.Models
{
    public class Movie
    {
        public int MovieId { get; set; }
        public string Title { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public int? GenreId { get; set; }
        public int? DirectorId { get; set; }
        public string CountryId { get; set; }
        public int? Length { get; set; }
    }

}