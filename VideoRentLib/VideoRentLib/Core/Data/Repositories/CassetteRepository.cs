using System;
using System.Data.SqlClient;
using VideoRentLib.Core.Models;

namespace VideoRentLib.Core.Data.Repositories
{
    public class CassetteRepository : RepositoryBase<Cassette>
    {
        public CassetteRepository(DatabaseConnection database) : base(database) { }

        protected override string TableName
        {
            get { return "ml.Cassette"; }
        }

        protected override Cassette ReadEntity(SqlDataReader reader)
        {
            Cassette item = new Cassette();
            item.CassetteNumber = Convert.ToInt32(reader["cassette_number"]);
            item.DepositAmount = reader["cassette_deposit_amount"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["cassette_deposit_amount"]);
            item.Drp = reader["cassette_drp"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["cassette_drp"]);
            item.TotalCopies = reader["total_copies"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["total_copies"]);
            item.AvailableCopies = reader["available_copies"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["available_copies"]);
            return item;
        }
    }
}
