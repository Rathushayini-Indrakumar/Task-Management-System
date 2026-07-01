using Microsoft.Data.SqlClient;

namespace Task_Management_System.Repositories
{
    public class DatabaseSetup
    {

        private readonly string masterConnection =
        "Server=(localdb)\\MSSQLLocalDB;Database=master;Trusted_Connection=True;TrustServerCertificate=True;";


        private readonly string dbConnection =
        "Server=(localdb)\\MSSQLLocalDB;Database=TaskManagementDb;Trusted_Connection=True;TrustServerCertificate=True;";



        public void CreateTables()
        {

            // Create database

            using (SqlConnection con = new SqlConnection(masterConnection))
            {

                con.Open();


                string createDb = @"

                IF NOT EXISTS
                (
                    SELECT name 
                    FROM sys.databases
                    WHERE name='TaskManagementDb'
                )

                BEGIN

                    CREATE DATABASE TaskManagementDb

                END

                ";


                SqlCommand cmd = new SqlCommand(createDb, con);

                cmd.ExecuteNonQuery();

            }




            // Create tables inside TaskManagementDb

            using (SqlConnection con = new SqlConnection(dbConnection))
            {

                con.Open();


                string query = @"

                DROP TABLE IF EXISTS Tasks;

                DROP TABLE IF EXISTS Users;



                CREATE TABLE Users
                (
                    UserId INT IDENTITY(1,1) PRIMARY KEY,
                    UserName NVARCHAR(100),
                    Email NVARCHAR(100)
                );



                CREATE TABLE Tasks
                (
                    TaskId INT IDENTITY(1,1) PRIMARY KEY,
                    Title NVARCHAR(200),
                    Description NVARCHAR(MAX),
                    Status NVARCHAR(50),
                    CreatedDate DATETIME DEFAULT GETDATE(),
                    UserId INT,

                    CONSTRAINT FK_Task_User
                    FOREIGN KEY(UserId)
                    REFERENCES Users(UserId)
                );



                INSERT INTO Users
                (UserName, Email)

                VALUES

                ('Rathu','rathu@gmail.com'),
                ('Kavi','kavi@gmail.com');



                INSERT INTO Tasks
                (Title,Description,Status,UserId)

                VALUES

                ('Learn ASP.NET Core',
                'Create Web API using ADO.NET',
                'Pending',
                1);

                ";


                SqlCommand cmd = new SqlCommand(query, con);

                cmd.ExecuteNonQuery();

            }


        }

    }
}