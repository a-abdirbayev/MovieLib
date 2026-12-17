using System;
using System.Data.SqlClient;
using VideoRentLib.Core.Models;

namespace VideoRentLib.Core.Data.Repositories
{
    public class CassetteRentalRepository : RepositoryBase<CassetteRental>
    {
        public CassetteRentalRepository(DatabaseConnection database) : base(database) { }

        protected override string TableName
        {
            get { return "ml.CassetteRental"; }
        }

        protected override CassetteRental ReadEntity(SqlDataReader reader)
        {
            CassetteRental item = new CassetteRental();
            item.CassetteNumber = reader["cassette_number"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["cassette_number"]);
            item.ClientId = reader["client_id"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["client_id"]);
            item.RentalDate = reader["rental_date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["rental_date"]);
            item.RentId = reader["rent_id"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["rent_id"]);
            item.ReturnDate = reader["return_date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["return_date"]);
            item.RentalDurationDays = Convert.ToInt32(reader["rental_duration_days"]);
            return item;
        }
    }
}
