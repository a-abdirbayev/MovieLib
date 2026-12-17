using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using VideoRentLib.Core.Models;

namespace VideoRentLib.Core.Data.Repositories
{
    public class GenreRepository
    {
        private readonly DatabaseConnection _database;
        public GenreRepository(DatabaseConnection database)
        {
            _database = database;
        }

        public List<Genre> GetAll()
        {
            List<Genre> genres = new List<Genre>();

            using (SqlConnection connection =
                _database.OpenConnection())
            {
                string query = "SELECT * FROM ml.Genre";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                            genres.Add(ReadGenre(reader));
                    }
                }
            }

            return genres;
        }

        private Genre ReadGenre(SqlDataReader reader)
        {
            Genre genre = new Genre();

            genre.GenreId =
                Convert.ToInt32(reader["genre_id"]);

            genre.Name =
                reader["genre_name"] as string;

            return genre;
        }
    }
}
