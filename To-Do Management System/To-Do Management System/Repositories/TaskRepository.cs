using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using To_Do_Management_System.Entities;

namespace To_Do_Management_System.Repositories
{
    public class TaskRepository
    {
        private string _connectionString;

        public TaskRepository(string connectionString)
        {
            this._connectionString = connectionString;
        }

        public List<TaskItem> GetTasksByUsername(string userName)
        {
            List<TaskItem> _userData = new List<TaskItem>();

            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                conn.Open();

                string query = "SELECT * from tasks where username = @un";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@un", userName);

                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                    _userData.Add(new TaskItem(reader[0].ToString(), reader[2].ToString(), reader[3].ToString(), reader[4].ToString(), reader[5].ToString(), ((DateTime)reader[6]).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture)));

                return _userData;
            }
        }

        public (bool singleRowChanged, string message) UpdateTaskStatusById(string id, string newStatus)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "UPDATE tasks SET status=@newstatus WHERE id = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@newstatus", newStatus);
                    cmd.Parameters.AddWithValue("@id", id);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    return (rowsAffected == 1, "");
                }
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool singleRowChanged, string message) DeleteTaskById(string id)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    // delete task with given id
                    string query = "DELETE FROM tasks WHERE id = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@id", id);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    return (rowsAffected == 1, "");
                }
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool singleRowChanged, string message) UpdateTaskById(TaskItem newTask)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    // update task with given id
                    string query = "UPDATE tasks SET title=@newtitle, descr=@newdesc, priority=@newpr, deadline=@newdl WHERE id = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@newtitle", newTask.Title);
                    cmd.Parameters.AddWithValue("@newdesc", newTask.Desc);
                    cmd.Parameters.AddWithValue("@newpr", newTask.Priority);
                    cmd.Parameters.AddWithValue("@newdl", DateTime.ParseExact(newTask.Deadline, "MM/dd/yyyy", CultureInfo.InvariantCulture).ToString("yyyy/MM/dd", CultureInfo.InvariantCulture));
                    cmd.Parameters.AddWithValue("@id", newTask.Id);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    return (rowsAffected == 1, "");
                }
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (string lastId, string message) AddTask(TaskItem task, string username)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    // insert new task to db
                    string query = "INSERT INTO tasks (`username`, `status`, `title`, `descr`, `priority`, `deadline`) VALUES (@un, @stat, @title, @desc, @priority, @dl)";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@un", username);
                    cmd.Parameters.AddWithValue("@stat", task.Pending);
                    cmd.Parameters.AddWithValue("@title", task.Title);
                    cmd.Parameters.AddWithValue("@desc", task.Desc);
                    cmd.Parameters.AddWithValue("@priority", task.Priority);
                    cmd.Parameters.AddWithValue("@dl", DateTime.ParseExact(task.Deadline, "MM/dd/yyyy", CultureInfo.InvariantCulture).ToString("yyyy/MM/dd", CultureInfo.InvariantCulture));

                    cmd.ExecuteNonQuery();

                    //get the new generated id and return it
                    return (cmd.LastInsertedId.ToString(), "");
                }
            }
            catch (Exception ex)
            {
                return (null, ex.Message);
            }
        }


    }
    
}
