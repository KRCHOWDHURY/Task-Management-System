using System.Configuration;
using System.Data.SqlClient;

namespace TaskManagementSystem
{
    // The connection string is stored once, in App.config.
    public static class DatabaseHelper
    {
        // SQL Server error numbers for a UNIQUE constraint / index violation
        private const int UniqueConstraintError = 2627;
        private const int UniqueIndexError = 2601;

        public static SqlConnection CreateConnection()
        {
            ConnectionStringSettings settings =
                ConfigurationManager.ConnectionStrings["TaskManagementDB"];

            if (settings == null)
                throw new ConfigurationErrorsException(
                    "Connection string 'TaskManagementDB' is missing in App.config.");

            return new SqlConnection(settings.ConnectionString);
        }

        public static bool IsDuplicateError(SqlException ex)
        {
            return ex.Number == UniqueConstraintError ||
                   ex.Number == UniqueIndexError;
        }
    }
}
