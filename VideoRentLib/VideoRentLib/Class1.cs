using System;
using System.Data;
using System.Data.SqlClient;


namespace VideoRentLib
{
    public class DataBase
    {
        private string connectionString =
            "Server=127.0.0.2,1433;" +
            "Database=MovieLib;" +
            "Integrated Security=True";

        public DataTable GetMovies()
        {


            DataTable table = new DataTable();

            return table;
        }
    }
}
