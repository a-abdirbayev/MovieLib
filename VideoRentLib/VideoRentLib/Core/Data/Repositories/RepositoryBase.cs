using System.Collections.Generic;
using System.Data.SqlClient;

namespace VideoRentLib.Core.Data.Repositories
{
    public abstract class RepositoryBase<T>
    {
        protected readonly DatabaseConnection _database;
        protected RepositoryBase(DatabaseConnection database) { _database = database; }
        protected abstract string TableName { get; }
        protected abstract T ReadEntity(SqlDataReader reader);
        public List<T> GetAll()
        {
            List<T> items = new List<T>();
            using (SqlConnection connection = _database.OpenConnection())
            using (SqlCommand command = new SqlCommand("SELECT * FROM " + TableName, connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read()) items.Add(ReadEntity(reader));
            }
            return items;
        }
    }
}
