using System;
using System.Data.SqlClient;
using VideoRentLib.Core.Models;

namespace VideoRentLib.Core.Data.Repositories
{
    public class RentalTypeRepository : RepositoryBase<RentalType>
    {
        public RentalTypeRepository(DatabaseConnection database) : base(database) { }

        protected override string TableName
        {
            get { return "ml.RentalType"; }
        }

        protected override RentalType ReadEntity(SqlDataReader reader)
        {
            RentalType item = new RentalType();
            item.RentId = Convert.ToInt32(reader["rent_id"]);
            item.Name = reader["rent_name"] as string;
            return item;
        }
    }
}
