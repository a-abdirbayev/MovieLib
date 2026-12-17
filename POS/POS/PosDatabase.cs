using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Xml;
using VideoRentLib.Core.Data;

namespace POS
{
    internal sealed class PosDatabase
    {
        private readonly DatabaseConnection database;

        public PosDatabase()
        {
            string value = Environment.GetEnvironmentVariable("VIDEORENT_POS_CONNECTION");
            ConnectionStringSettings configured = ConfigurationManager.ConnectionStrings["MovieLib"];
            if (String.IsNullOrEmpty(value) && configured != null)
                value = configured.ConnectionString;

            if (String.IsNullOrEmpty(value))
            {
                string path = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                    @"..\..\..\..\VideoRental\VideoRental\Web.config"));
                if (File.Exists(path))
                {
                    XmlDocument config = new XmlDocument();
                    config.XmlResolver = null;
                    config.Load(path);
                    XmlNode node = config.SelectSingleNode("/configuration/connectionStrings/add[@name='MovieLib']/@connectionString");
                    if (node != null)
                        value = node.Value;
                }
            }

            if (String.IsNullOrEmpty(value))
                throw new InvalidOperationException("Задайте строку подключения MovieLib в POS.exe.config или VIDEORENT_POS_CONNECTION.");

            SqlConnectionStringBuilder settings = new SqlConnectionStringBuilder(value);
            settings.ConnectTimeout = 5;
            database = new DatabaseConnection(settings.ConnectionString);
        }

        public DatabaseConnection Connection { get { return database; } }

        public DataTable Read(string query)
        {
            using (SqlConnection connection = database.OpenConnection())
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
            {
                DataTable result = new DataTable();
                adapter.Fill(result);
                return result;
            }
        }

        public void AddClient(string name, string phone, string address)
        {
            using (SqlConnection connection = database.OpenConnection())
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = @"INSERT INTO ml.Client (client_name, client_phone, client_address)
                    VALUES (@name, @phone, @address)";
                command.Parameters.Add("@name", SqlDbType.NVarChar).Value = name;
                command.Parameters.Add("@phone", SqlDbType.NVarChar).Value = phone;
                command.Parameters.Add("@address", SqlDbType.NVarChar).Value = address;
                command.ExecuteNonQuery();
            }
        }

        public void AddPayment(int client, int count, decimal deposit, decimal service, decimal extra)
        {
            using (SqlConnection connection = database.OpenConnection())
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = @"INSERT INTO ml.Payment
                    (client_id, cassette_count, payment_date, deposit, service_cost, additional_pay)
                    VALUES (@client, @count, GETDATE(), @deposit, @service, @extra)";
                command.Parameters.Add("@client", SqlDbType.Int).Value = client;
                command.Parameters.Add("@count", SqlDbType.Int).Value = count;
                command.Parameters.Add("@deposit", SqlDbType.Decimal).Value = deposit;
                command.Parameters.Add("@service", SqlDbType.Decimal).Value = service;
                command.Parameters.Add("@extra", SqlDbType.Decimal).Value = extra;
                command.ExecuteNonQuery();
            }
        }

        public void Issue(int cassette, int client, int rentalType, int days)
        {
            ChangeRental(cassette, -1, delegate(SqlCommand command)
            {
                command.CommandText = @"SET NOCOUNT ON;
                    DECLARE @created TABLE (issued nvarchar(40));
                    INSERT INTO ml.CassetteRental
                    (cassette_number, client_id, rental_date, rent_id, rental_duration_days)
                    OUTPUT CONVERT(nvarchar(40), INSERTED.rental_date, 126) INTO @created
                    VALUES (@cassette, @client, GETDATE(), @type, @days);
                    SELECT COUNT(*) FROM ml.CassetteRental AS r
                    INNER JOIN @created AS i ON i.issued = CONVERT(nvarchar(40), r.rental_date, 126)
                    WHERE r.cassette_number = @cassette AND r.client_id = @client
                      AND r.rent_id = @type AND r.return_date IS NULL;";
                command.Parameters.Add("@client", SqlDbType.Int).Value = client;
                command.Parameters.Add("@type", SqlDbType.Int).Value = rentalType;
                command.Parameters.Add("@days", SqlDbType.Int).Value = days;
                if ((int)command.ExecuteScalar() != 1)
                    throw new InvalidOperationException("Для этого клиента уже есть совпадающая открытая выдача кассеты.");
            });
        }

        public void Return(int cassette, object client, object rentalType, object issued)
        {
            ChangeRental(cassette, 1, delegate(SqlCommand command)
            {
                command.CommandText = @"SET NOCOUNT ON;
                    DECLARE @changed TABLE (cassette_number int);
                    UPDATE ml.CassetteRental SET return_date = GETDATE()
                    OUTPUT INSERTED.cassette_number INTO @changed
                    WHERE cassette_number = @cassette AND return_date IS NULL
                      AND (client_id = @client OR (client_id IS NULL AND @client IS NULL))
                      AND (rent_id = @type OR (rent_id IS NULL AND @type IS NULL))
                      AND (CONVERT(nvarchar(40), rental_date, 126) = @issued
                           OR (rental_date IS NULL AND @issued IS NULL));
                    SELECT COUNT(*) FROM @changed;";
                command.Parameters.Add("@client", SqlDbType.Int).Value = client;
                command.Parameters.Add("@type", SqlDbType.Int).Value = rentalType;
                command.Parameters.Add("@issued", SqlDbType.NVarChar, 40).Value = issued;
                if ((int)command.ExecuteScalar() != 1)
                    throw new InvalidOperationException("Выдача уже закрыта или запись неоднозначна. Обновите список.");
            });
        }

        private void ChangeRental(int cassette, int delta, Action<SqlCommand> change)
        {
            using (SqlConnection connection = database.OpenConnection())
            using (SqlTransaction transaction = connection.BeginTransaction())
            using (SqlCommand command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.Parameters.Add("@cassette", SqlDbType.Int).Value = cassette;
                command.CommandText = @"SELECT available_copies, total_copies
                    FROM ml.Cassette WITH (UPDLOCK, HOLDLOCK) WHERE cassette_number = @cassette";
                int available;
                int total;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read() || reader.IsDBNull(0) || reader.IsDBNull(1))
                        throw new InvalidOperationException("Остаток кассеты не задан.");
                    available = Convert.ToInt32(reader[0]);
                    total = Convert.ToInt32(reader[1]);
                }

                int next = available + delta;
                if (available < 0 || available > total || next < 0 || next > total)
                    throw new InvalidOperationException(delta < 0
                        ? "Выдача невозможна. Проверьте остаток кассеты."
                        : "Возврат превышает учётное количество копий.");

                change(command);

                command.CommandText = "SELECT available_copies FROM ml.Cassette WHERE cassette_number = @cassette";
                object actual = command.ExecuteScalar();
                if (actual == null || actual == DBNull.Value)
                    throw new InvalidOperationException("Остаток кассеты недоступен.");

                if (Convert.ToInt32(actual) == available)
                {
                    command.CommandText = "UPDATE ml.Cassette SET available_copies = @next WHERE cassette_number = @cassette";
                    command.Parameters.Add("@next", SqlDbType.Int).Value = next;
                    command.ExecuteNonQuery();
                    command.CommandText = "SELECT available_copies FROM ml.Cassette WHERE cassette_number = @cassette";
                    actual = command.ExecuteScalar();
                }

                if (actual == null || actual == DBNull.Value || Convert.ToInt32(actual) != next)
                    throw new InvalidOperationException("Операция отменена из-за расхождения в остатках.");
                transaction.Commit();
            }
        }
    }
}
