using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using VideoRentLib.Core.Data;
using VideoRentLib.Core.Models;

namespace VideoRentLib.Core.Data.Repositories
{
    public class CatalogRepository
    {
        private readonly DatabaseConnection _database;

        public CatalogRepository(DatabaseConnection database)
        {
            _database = database;
        }

        public List<CatalogMovie> GetAll()
        {
            return ExecuteQuery(
                "SELECT * FROM ml.BetterViewMovies ORDER BY movie_title");
        }

        public CatalogMovie GetById(int movieId)
        {
            List<CatalogMovie> movies = ExecuteQuery(
                "SELECT * FROM ml.BetterViewMovies " +
                "WHERE movie_id = @id",
                new SqlParameter("@id", movieId));

            return movies.Count > 0 ? movies[0] : null;
        }

        public List<CatalogMovie> Search(string title)
        {
            return ExecuteQuery(
                "SELECT * FROM ml.BetterViewMovies " +
                "WHERE movie_title LIKE @title " +
                "ORDER BY movie_title",
                new SqlParameter("@title", "%" + title + "%"));
        }

        public List<CatalogMovie> GetByGenre(int genreId)
        {
            return ExecuteQuery(
                "SELECT v.* FROM ml.BetterViewMovies AS v " +
                "INNER JOIN ml.Movie AS m " +
                "ON v.movie_id = m.movie_id " +
                "WHERE m.genre_id = @genre " +
                "ORDER BY v.movie_title",
                new SqlParameter("@genre", genreId));
        }

        public int GetAvailableCopies(int movieId)
        {
            string query =
                "SELECT ISNULL(SUM(c.available_copies), 0) " +
                "FROM ml.Cassette AS c " +
                "INNER JOIN ml.CassetteContent AS cc " +
                "ON c.cassette_number = cc.cassette_number " +
                "WHERE cc.movie_id = @id " +
                "AND c.available_copies > 0";

            using (SqlConnection connection =
                _database.OpenConnection())
            {
                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@id", SqlDbType.Int).Value = movieId;

                    return Convert.ToInt32(
                        command.ExecuteScalar());
                }
            }
        }

        private List<CatalogMovie> ExecuteQuery(
            string query, params SqlParameter[] parameters)
        {
            List<CatalogMovie> movies =
                new List<CatalogMovie>();

            using (SqlConnection connection =
                _database.OpenConnection())
            {
                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddRange(parameters);

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            movies.Add(ReadMovie(reader));
                        }
                    }
                }
            }

            return movies;
        }

        private CatalogMovie ReadMovie(SqlDataReader reader)
        {
            CatalogMovie movie = new CatalogMovie();

            movie.MovieId =
                Convert.ToInt32(reader["movie_id"]);

            movie.Title =
                reader["movie_title"] as string;

            movie.ReleaseDate =
                reader["movie_release_date"] == DBNull.Value
                ? (DateTime?)null
                : Convert.ToDateTime(reader["movie_release_date"]);

            movie.Genre =
                reader["genre_name"] as string;

            movie.Director =
                reader["director_name"] as string;

            movie.Country =
                reader["country_name"] as string;

            movie.Length =
                reader["movie_length"] as int?;

            return movie;
        }
    }
}
