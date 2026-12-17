using System;
using System.Data.SqlClient;
using VideoRentLib.Core.Models;

namespace VideoRentLib.Core.Data.Repositories
{
    public class CountryRepository : RepositoryBase<Country>
    {
        public CountryRepository(DatabaseConnection database) : base(database) { }

        protected override string TableName
        {
            get { return "ml.Country"; }
        }

        protected override Country ReadEntity(SqlDataReader reader)
        {
            Country item = new Country();
            item.CountryId = reader["country_id"] as string;
            item.Name = reader["country_name"] as string;
            return item;
        }
    }
}
