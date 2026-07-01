using Microsoft.Data.SqlClient;
using Task_Management_System.Models;

namespace Task_Management_System.Repositories
{
    public class TaskRepository : ITaskRepository
    {

        private readonly DbConnection _dbConnection;


        public TaskRepository(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }



        public List<TaskItem> GetAllTasks()
        {

            List<TaskItem> tasks = new List<TaskItem>();


            using (SqlConnection con = _dbConnection.GetConnection())
            {

                con.Open();


                string query =
                "SELECT * FROM Tasks";


                SqlCommand cmd = new SqlCommand(query, con);


                SqlDataReader reader = cmd.ExecuteReader();


                while (reader.Read())
                {

                    tasks.Add(new TaskItem
                    {
                        TaskId = Convert.ToInt32(reader["TaskId"]),

                        Title = reader["Title"].ToString(),

                        Description = reader["Description"].ToString(),

                        Status = reader["Status"].ToString(),

                        CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),

                        UserId = Convert.ToInt32(reader["UserId"])

                    });

                }

            }


            return tasks;
        }





        public TaskItem GetTaskById(int id)
        {

            TaskItem task = null;


            using (SqlConnection con = _dbConnection.GetConnection())
            {

                con.Open();


                string query =
                "SELECT * FROM Tasks WHERE TaskId=@id";


                SqlCommand cmd = new SqlCommand(query, con);


                cmd.Parameters.AddWithValue("@id", id);



                SqlDataReader reader = cmd.ExecuteReader();



                if (reader.Read())
                {

                    task = new TaskItem
                    {

                        TaskId = Convert.ToInt32(reader["TaskId"]),

                        Title = reader["Title"].ToString(),

                        Description = reader["Description"].ToString(),

                        Status = reader["Status"].ToString(),

                        CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),

                        UserId = Convert.ToInt32(reader["UserId"])

                    };

                }

            }


            return task;

        }





        public bool AddTask(TaskItem task)
        {

            using (SqlConnection con = _dbConnection.GetConnection())
            {

                con.Open();


                string query =
                @"INSERT INTO Tasks
                (Title,Description,Status,UserId)
                VALUES
                (@title,@description,@status,@userid)";


                SqlCommand cmd = new SqlCommand(query, con);


                cmd.Parameters.AddWithValue("@title", task.Title);

                cmd.Parameters.AddWithValue("@description", task.Description);

                cmd.Parameters.AddWithValue("@status", task.Status);

                cmd.Parameters.AddWithValue("@userid", task.UserId);


                return cmd.ExecuteNonQuery() > 0;

            }

        }



        public bool UpdateTask(TaskItem task)
        {

            using (SqlConnection con = _dbConnection.GetConnection())
            {

                con.Open();


                string query =
                @"UPDATE Tasks SET
                Title=@title,
                Description=@description,
                Status=@status,
                UserId=@userid
                WHERE TaskId=@id";


                SqlCommand cmd = new SqlCommand(query, con);


                cmd.Parameters.AddWithValue("@title", task.Title);

                cmd.Parameters.AddWithValue("@description", task.Description);

                cmd.Parameters.AddWithValue("@status", task.Status);

                cmd.Parameters.AddWithValue("@userid", task.UserId);

                cmd.Parameters.AddWithValue("@id", task.TaskId);


                return cmd.ExecuteNonQuery() > 0;

            }

        }



        public bool DeleteTask(int id)
        {

            using (SqlConnection con = _dbConnection.GetConnection())
            {

                con.Open();


                string query =
                "DELETE FROM Tasks WHERE TaskId=@id";


                SqlCommand cmd = new SqlCommand(query, con);


                cmd.Parameters.AddWithValue("@id", id);


                return cmd.ExecuteNonQuery() > 0;

            }

        }


    }
}