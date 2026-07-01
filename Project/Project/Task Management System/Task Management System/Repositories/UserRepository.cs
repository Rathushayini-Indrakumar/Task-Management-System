using Microsoft.Data.SqlClient;
using Task_Management_System.Models;

namespace Task_Management_System.Repositories
{
    public class UserRepository : IUserRepository
    {

        private readonly DbConnection _dbConnection;


        public UserRepository(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }



        public List<User> GetAllUsers()
        {
            List<User> users = new List<User>();

            using (SqlConnection con = _dbConnection.GetConnection())
            {
                con.Open();

                string query = "SELECT * FROM Users";

                SqlCommand cmd = new SqlCommand(query, con);

                SqlDataReader reader = cmd.ExecuteReader();


                while (reader.Read())
                {
                    users.Add(new User
                    {
                        UserId = Convert.ToInt32(reader["UserId"]),
                        UserName = reader["UserName"].ToString(),
                        Email = reader["Email"].ToString()
                    });
                }
            }


            return users;
        }





        public User GetUserById(int id)
        {

            User user = null;


            using (SqlConnection con = _dbConnection.GetConnection())
            {
                con.Open();


                string query =
                "SELECT * FROM Users WHERE UserId=@id";


                SqlCommand cmd = new SqlCommand(query, con);


                cmd.Parameters.AddWithValue("@id", id);


                SqlDataReader reader = cmd.ExecuteReader();


                if (reader.Read())
                {
                    user = new User
                    {
                        UserId = Convert.ToInt32(reader["UserId"]),

                        UserName = reader["UserName"].ToString(),

                        Email = reader["Email"].ToString()
                    };
                }

            }


            return user;

        }





        public bool AddUser(User user)
        {

            using (SqlConnection con = _dbConnection.GetConnection())
            {

                con.Open();


                string query =
                @"INSERT INTO Users(UserName, Email)
                  VALUES(@UserName,@Email)";


                SqlCommand cmd = new SqlCommand(query, con);


                cmd.Parameters.AddWithValue("@UserName", user.UserName);

                cmd.Parameters.AddWithValue("@Email", user.Email);



                return cmd.ExecuteNonQuery() > 0;

            }

        }

    }
}