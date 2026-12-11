using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductAPP.Util
{
    internal class DbConn
    {
        public static SqlConnection GetConnection()
        {
            string connectionString = PropertyUtil.GetPropertyString();

            SqlConnection connection=new SqlConnection(connectionString);
            return connection;
        }
    }
}
