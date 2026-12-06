using System;
using Npgsql;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDB
{
    public class DBConnection
    {
        private string connectionString;
        private NpgsqlConnection connection;

        public DBConnection(string host, int port, string username, string password, string database)
        {
            connectionString = $"Host={host};Port={port};Username={username};Password={password};Database={database};";
            connection = new NpgsqlConnection(connectionString);
        }

        public string GetConnectionString()
        {
            return connectionString;
        }

        public NpgsqlConnection GetConnection()
        {
            if (connection.State != ConnectionState.Open)
                connection.Open();
            return connection;
        }

        public void OpenConnection()
        {
            if (connection.State != ConnectionState.Open)
                connection.Open();
        }

        public void CloseConnection()
        {
            if (connection.State != ConnectionState.Closed)
                connection.Close();
        }
    }
}
