using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MozaikaApp
{
    public class DBConnection
    {
        private SqlConnection sqlConnection;
        
        public void SetConnection()
        {
            string connectionString = $@"Data Source=DORINMAXIK\SQLEXPRESS;Initial Catalog=DB_Mozaika;Integrated Security=True;";
            sqlConnection = new SqlConnection(connectionString);
        }

        public void openConnection()
        {
            if (sqlConnection.State == System.Data.ConnectionState.Closed)
            {
                sqlConnection.Open();
            }
        }

        public void closeConnection()
        {
            if (sqlConnection.State == System.Data.ConnectionState.Open)
            {
                sqlConnection.Close();
            }
        }

        public SqlConnection getConnection()
        {
            return sqlConnection;
        }


    }
}
