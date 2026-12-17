using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using VideoRentLib.Core.Models;

namespace VideoRentLib.Core.Data.Repositories
{
    public class DirectorRepository
    {
        private readonly DatabaseConnection _database;

        public DirectorRepository(DatabaseConnection database)
        {
            _database = database;
        }

        public List<Director> GetAll()
        {
            List<Director> directors = new List<Director>();

            using (SqlConnection connection =
                _database.OpenConnection())
            {
                string query = "SELECT * FROM ml.Director";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            directors.Add(ReadDirector(reader));
                        }
                    }
                }
            }

            return directors;
        }

        private Director ReadDirector(SqlDataReader reader)
        {
            Director director = new Director();

            director.DirectorId =
                Convert.ToInt32(reader["director_id"]);

            director.Name =
                reader["director_name"] as string;

            return director;
        }
    }
}
