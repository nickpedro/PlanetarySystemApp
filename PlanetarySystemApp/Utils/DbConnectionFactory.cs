using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace PlanetarySystemApp.Utils
{
    public static class DbConnectionFactory
    {
        private static readonly string connectionString =
            @"Server=PC-PEDRO;Database=PlanetarySystemDB;Trusted_Connection=True;";

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}