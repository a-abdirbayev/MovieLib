using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using VideoRentLib.Core.Models;

namespace VideoRentLib.Core.Data.Repositories
{
    public class MovieRepository
    {
        private readonly DatabaseConnection _database;

        public MovieRepository(DatabaseConnection database)
        {
            _database = database;
        }

        public List<Movie> GetAll()
        {
            List<Movie> movies = new List<Movie>();

            using (SqlConnection connection =
                _database.OpenConnection())
            {
                string query = "SELECT * FROM ml.Movie";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = 
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                            movies.Add(ReadMovie(reader));
                    }
                }    
            }

            return movies;
        }

        private Movie ReadMovie(SqlDataReader reader)
        {
            Movie movie = new Movie();

            movie.MovieId = (int)reader["movie_id"];
            movie.Title = reader["movie_title"] as string;

            movie.ReleaseDate =
                reader["movie_release_date"] == DBNull.Value
                ? (DateTime?)null
                : Convert.ToDateTime(reader["movie_release_date"]);

            movie.GenreId = reader["genre_id"] as int?;
            movie.DirectorId = reader["director_id"] as int?;
            movie.CountryId = reader["country_id"] as string;
            movie.Length = reader["movie_length"] as int?;

            return movie;
        }
    }
}
