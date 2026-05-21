using MySql.Data.MySqlClient; // provides the necessary classes like MySqlConnection, MySqlCommand, etc. to interact with a MySQL database
using System;
using System.Collections.Generic;
using System.Text;

namespace BankManagementSystem  // namespace acts as a container to organize your code project (BankManagementSystem)
{
      class DbConnection
    {
        private  string ConnectionString = "server=localhost;user id=root;password=87134125;database=BankManagementSystem"; // Connection string contains the necessary information to establish a connection to the MySQL database (server, user id, password, database name)
        public  MySqlConnection GetConnection() // method that returns a MySqlConnection object, which can be used to interact with the database
        {
            MySqlConnection connection = new MySqlConnection(ConnectionString); // Create a new MySqlConnection object using the connection string
            return connection;
        }
    }
}
