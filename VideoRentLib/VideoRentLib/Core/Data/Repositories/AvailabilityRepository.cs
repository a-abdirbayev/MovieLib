using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using VideoRentLib.Core.Data;
using VideoRentLib.Core.Models;

namespace VideoRentLib.Core.Repositories
{
    public class AvailabilityRepository
    {
        private readonly DatabaseConnection _database;

        public AvailabilityRepository(DatabaseConnection database)
        {
            _database = database;
        }

        public List<CassetteAvailability> GetByMovieId(int movieId)
        {
            List<CassetteAvailability> result =
                new List<CassetteAvailability>();

            string query = @"
                SELECT *
                FROM ml.MovieAvailability
                WHERE movie_id = @movie_id
                ORDER BY cassette_number";

            using (SqlConnection connection =
                _database.OpenConnection())
            {
                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@movie_id", SqlDbType.Int)
                        .Value = movieId;

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            CassetteAvailability item =
                                new CassetteAvailability();

                            item.MovieId =
                                (int)reader["movie_id"];

                            item.MovieTitle =
                                Convert.ToString(reader["movie_title"]);

                            item.CassetteNumber =
                                (int)reader["cassette_number"];

                            item.TotalCopies =
                                reader["total_copies"] as int?;

                            item.AvailableCopies =
                                reader["available_copies"] as int?;

                            item.DepositAmount =
                                reader["cassette_deposit_amount"] as decimal?;

                            item.DailyRentalPrice =
                                reader["cassette_drp"] as decimal?;

                            item.AvailabilityStatus =
                                Convert.ToString(
                                    reader["availability_status"]);

                            result.Add(item);
                        }
                    }
                }
            }

            return result;
        }
    }
}