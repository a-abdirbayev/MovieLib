//DEPRECATED IDEA

using VideoRentLib.Core.Data;
using VideoRentLib.Core.Models;
using System;
using System.Data;
using System.Data.SqlClient;

namespace VideoRentLib.Core.Repositories
{
    public class WebAccountRepository
    {
        private readonly DatabaseConnection _database;

        public WebAccountRepository(DatabaseConnection database)
        {
            _database = database;
        }

        public int CreateAccount(
            string name,
            string address,
            string phone,
            WebAccount account)
        {
            using (SqlConnection connection =
                _database.OpenConnection())
            {
                using (SqlTransaction transaction =
                    connection.BeginTransaction())
                {
                    try
                    {
                        int clientId;

                        string clientQuery = @"
                            INSERT INTO ml.Client
                            (
                                client_name,
                                client_address,
                                client_phone
                            )
                            OUTPUT INSERTED.client_id
                            VALUES
                            (
                                @name,
                                @address,
                                @phone
                            )";

                        using (SqlCommand command =
                            new SqlCommand(
                                clientQuery,
                                connection,
                                transaction))
                        {
                            command.Parameters.Add(
                                "@name", SqlDbType.VarChar, 50)
                                .Value = name;

                            command.Parameters.Add(
                                "@address", SqlDbType.VarChar, 100)
                                .Value = (object)address ?? DBNull.Value;

                            command.Parameters.Add(
                                "@phone", SqlDbType.VarChar, 20)
                                .Value = (object)phone ?? DBNull.Value;

                            clientId =
                                Convert.ToInt32(command.ExecuteScalar());
                        }

                        string accountQuery = @"
                            INSERT INTO ml.WebAccount
                            (
                                client_id,
                                username,
                                password_hash,
                                password_salt,
                                password_iterations
                            )
                            VALUES
                            (
                                @client_id,
                                @username,
                                @hash,
                                @salt,
                                @iterations
                            )";

                        using (SqlCommand command =
                            new SqlCommand(
                                accountQuery,
                                connection,
                                transaction))
                        {
                            command.Parameters.Add(
                                "@client_id", SqlDbType.Int)
                                .Value = clientId;

                            command.Parameters.Add(
                                "@username", SqlDbType.VarChar, 50)
                                .Value = account.Username;

                            command.Parameters.Add(
                                "@hash", SqlDbType.VarBinary, 32)
                                .Value = account.PasswordHash;

                            command.Parameters.Add(
                                "@salt", SqlDbType.VarBinary, 32)
                                .Value = account.PasswordSalt;

                            command.Parameters.Add(
                                "@iterations", SqlDbType.Int)
                                .Value = account.PasswordIterations;

                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        return clientId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public WebAccount GetByUsername(string username)
        {
            string query = @"
                SELECT
                    account_id,
                    client_id,
                    username,
                    password_hash,
                    password_salt,
                    password_iterations,
                    created_at
                FROM ml.WebAccount
                WHERE username = @username";

            using (SqlConnection connection =
                _database.OpenConnection())
            {
                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@username", SqlDbType.VarChar, 50)
                        .Value = username;

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return null;

                        return new WebAccount
                        {
                            AccountId = reader.GetInt32(0),
                            ClientId = reader.GetInt32(1),
                            Username = reader.GetString(2),
                            PasswordHash = (byte[])reader[3],
                            PasswordSalt = (byte[])reader[4],
                            PasswordIterations = reader.GetInt32(5),
                            CreatedAt = reader.GetDateTime(6)
                        };
                    }
                }
            }
        }
    }
}