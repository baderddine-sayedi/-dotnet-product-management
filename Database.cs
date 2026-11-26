using MySqlConnector;

namespace ProductManagement
{
    public class Database
    {
        public static MySqlConnection GetConnection()
        {
            string connectionString =
                Environment.GetEnvironmentVariable("MYSQL_CONNECTION_STRING")
                ?? throw new InvalidOperationException(
                    "Configuration MySQL manquante.");

            return new MySqlConnection(connectionString);
        }
    }
}