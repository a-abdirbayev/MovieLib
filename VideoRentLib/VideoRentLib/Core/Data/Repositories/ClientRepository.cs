using System;
using System.Data.SqlClient;
using VideoRentLib.Core.Models;

namespace VideoRentLib.Core.Data.Repositories
{
    public class ClientRepository : RepositoryBase<Client>
    {
        public ClientRepository(DatabaseConnection database) : base(database) { }

        protected override string TableName
        {
            get { return "ml.Client"; }
        }

        protected override Client ReadEntity(SqlDataReader reader)
        {
            Client item = new Client();
            item.ClientId = Convert.ToInt32(reader["client_id"]);
            item.Name = reader["client_name"] as string;
            item.Address = reader["client_address"] as string;
            item.Phone = reader["client_phone"] as string;
            return item;
        }
    }
}
