using System.Configuration;

namespace HR_Manager
{
    public static class DatabaseConfig
    {
        // This makes the connection string available globally
        public static string ConnectionString
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            }
        }
    }
}