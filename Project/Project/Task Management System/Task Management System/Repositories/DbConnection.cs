using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Task_Management_System.Repositories
{
    public class DbConnection
    {

        private readonly IConfiguration _configuration;


        public DbConnection(IConfiguration configuration)
        {
            _configuration = configuration;
        }



        public SqlConnection GetConnection()
        {

            return new SqlConnection(
            "Server=(localdb)\\MSSQLLocalDB;Database=TaskManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
            );

        }

    }
}