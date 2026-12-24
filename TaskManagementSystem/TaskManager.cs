using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace TaskManagementSystem
{
    // Create, read, update and delete for the Tasks table
    public class TaskManager
    {
        public List<TaskItem> Items { get; private set; }

        public TaskManager()
        {
            Items = new List<TaskItem>();
        }

        // READ
        public void Load()
        {
            List<TaskItem> loadedTasks = new List<TaskItem>();

            string query = @"SELECT t.TaskId, t.Title, t.Description,
                       t.AssignedTo, t.Priority, t.Status, t.DueDate,
                       u.Username AS CreatedBy
                FROM Tasks t
                INNER JOIN Users u ON u.UserId = t.CreatedBy
                ORDER BY t.TaskId";

            using (SqlConnection con = DatabaseHelper.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        loadedTasks.Add(ReadTask(reader));
                    }
                }
            }

            Items = loadedTasks;
        }

        public TaskItem Find(int taskId)
        {
            return Items.FirstOrDefault(t => t.TaskId == taskId);
        }

        // CREATE
        public void Add(TaskItem task, int userId)
        {
            if (task.DueDate.HasValue && task.DueDate.Value < DateTime.Today)
                throw new ArgumentException(
                    "Due date of a new task cannot be in the past.");

            string query = @"INSERT INTO Tasks
                (Title, Description, AssignedTo, Priority, Status, DueDate, CreatedBy)
                VALUES
                (@Title, @Description, @AssignedTo, @Priority, @Status, @DueDate, @CreatedBy)";

            using (SqlCommand cmd = new SqlCommand(query))
            {
                AddTaskParameters(cmd, task);
                cmd.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = userId;

                Execute(cmd);
            }
        }

        // UPDATE
        public void Update(TaskItem task)
        {
            string query = @"UPDATE Tasks
                SET Title = @Title,
                    Description = @Description,
                    AssignedTo = @AssignedTo,
                    Priority = @Priority,
                    Status = @Status,
                    DueDate = @DueDate
                WHERE TaskId = @TaskId";

            using (SqlCommand cmd = new SqlCommand(query))
            {
                AddTaskParameters(cmd, task);
                cmd.Parameters.Add("@TaskId", SqlDbType.Int).Value = task.TaskId;

                Execute(cmd);
            }
        }

        // DELETE
        public void Remove(int taskId)
        {
            string query = "DELETE FROM Tasks WHERE TaskId = @TaskId";

            using (SqlCommand cmd = new SqlCommand(query))
            {
                cmd.Parameters.Add("@TaskId", SqlDbType.Int).Value = taskId;

                Execute(cmd);
            }
        }

        // Search by text, and by status when a status is given
        public List<TaskItem> Search(string text, string status)
        {
            string key = (text ?? "").Trim();

            return Items
                .Where(t => status == null || t.Status == status)
                .Where(t => Contains(t.Title, key) ||
                            Contains(t.Description, key) ||
                            Contains(t.AssignedTo, key) ||
                            Contains(t.Priority, key))
                .ToList();
        }

        private static bool Contains(string text, string key)
        {
            return text.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static TaskItem ReadTask(SqlDataReader reader)
        {
            int taskId = Convert.ToInt32(reader["TaskId"]);
            string title = reader["Title"].ToString();
            string description = reader["Description"].ToString();
            string assignedTo = reader["AssignedTo"].ToString();
            string priority = reader["Priority"].ToString();
            string status = reader["Status"].ToString();
            string createdBy = reader["CreatedBy"].ToString();

            if (reader["DueDate"] == DBNull.Value)
            {
                return new FlexibleTask(
                    taskId, title, description, assignedTo,
                    priority, status, createdBy);
            }

            return new DeadlineTask(
                taskId, title, description, assignedTo,
                priority, status, createdBy,
                Convert.ToDateTime(reader["DueDate"]));
        }

        private static void AddTaskParameters(SqlCommand cmd, TaskItem task)
        {
            cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 100)
                .Value = task.Title;
            cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 500)
                .Value = task.Description;
            cmd.Parameters.Add("@AssignedTo", SqlDbType.NVarChar, 100)
                .Value = task.AssignedTo;
            cmd.Parameters.Add("@Priority", SqlDbType.NVarChar, 10)
                .Value = task.Priority;
            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20)
                .Value = task.Status;
            cmd.Parameters.Add("@DueDate", SqlDbType.Date)
                .Value = (object)task.DueDate ?? DBNull.Value;
        }

        // Runs one INSERT, UPDATE or DELETE and checks that a row was changed
        private static void Execute(SqlCommand cmd)
        {
            try
            {
                using (SqlConnection con = DatabaseHelper.CreateConnection())
                {
                    cmd.Connection = con;
                    con.Open();

                    if (cmd.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException(
                            "This task was not found. It may already be deleted.");
                }
            }
            catch (SqlException ex)
            {
                if (DatabaseHelper.IsDuplicateError(ex))
                    throw new InvalidOperationException(
                        "The same task is already assigned to this person " +
                        "with the same due date.");

                throw;
            }
        }
    }
}
