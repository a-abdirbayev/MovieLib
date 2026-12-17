using System;
using System.Data.SqlClient;
using VideoRentLib.Core.Models;

namespace VideoRentLib.Core.Data.Repositories
{
    public class PaymentRepository : RepositoryBase<Payment>
    {
        public PaymentRepository(DatabaseConnection database) : base(database) { }

        protected override string TableName
        {
            get { return "ml.Payment"; }
        }

        protected override Payment ReadEntity(SqlDataReader reader)
        {
            Payment item = new Payment();
            item.PaymentId = Convert.ToInt32(reader["payment_id"]);
            item.ClientId = reader["client_id"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["client_id"]);
            item.CassetteCount = reader["cassette_count"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["cassette_count"]);
            item.PaymentDate = reader["payment_date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["payment_date"]);
            item.Deposit = reader["deposit"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["deposit"]);
            item.ServiceCost = reader["service_cost"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["service_cost"]);
            item.AdditionalPay = reader["additional_pay"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["additional_pay"]);
            return item;
        }
    }
}
