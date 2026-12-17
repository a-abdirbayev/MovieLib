using System;
using System.Data.SqlClient;
using VideoRentLib.Core.Models;

namespace VideoRentLib.Core.Data.Repositories
{
    public class CassetteContentRepository : RepositoryBase<CassetteContent>
    {
        public CassetteContentRepository(DatabaseConnection database) : base(database) { }

        protected override string TableName
        {
            get { return "ml.CassetteContent"; }
        }

        protected override CassetteContent ReadEntity(SqlDataReader reader)
        {
            CassetteContent item = new CassetteContent();
            item.CassetteNumber = Convert.ToInt32(reader["cassette_number"]);
            item.MovieId = Convert.ToInt32(reader["movie_id"]);
            return item;
        }
    }
}
