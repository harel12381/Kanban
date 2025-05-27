using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Reflection;
using log4net;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class TaskController
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private const string TaskTableName = "Task";
        private readonly string _connectionString;
        private readonly string _tableName;

        public TaskController()
        {
            Log.Info("TaskController constructor called.");
            string path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "kanban.db"));
            _connectionString = $"Data Source={path}; Version=3;";
            _tableName = TaskTableName;
        }

        private TaskDAL ConvertReaderToTask(SQLiteDataReader reader)
        {
            return new TaskDAL(
                reader.GetInt64(0),             // ID
                reader.GetString(1),            // Title
                reader.GetString(2),            // Description
                reader.GetInt64(3),             // AssigneeId
                DateTime.Parse(reader.GetString(4)), // CreationTime
                DateTime.Parse(reader.GetString(5))  // DueDate
            );
        }

        public List<TaskDAL> SelectAll()
        {
            List<TaskDAL> results = new List<TaskDAL>();
            using (var connection = new SQLiteConnection(_connectionString))
            {
                var command = new SQLiteCommand(null, connection);
                SQLiteDataReader reader = null;
                try
                {
                    connection.Open();
                    command.CommandText = $"SELECT * FROM {_tableName};";
                    reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        results.Add(ConvertReaderToTask(reader));
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("Error selecting all tasks.", ex);
                }
                finally
                {
                    reader?.Close();
                    command.Dispose();
                    connection.Close();
                }
                Log.Info("All tasks selected successfully.");
                return results;
            }
        }

        //public TaskDAL Select(long taskId)
        //{
        //    TaskDAL result = null;
        //    using (var connection = new SQLiteConnection(_connectionString))
        //    {
        //        var command = new SQLiteCommand(null, connection);
        //        SQLiteDataReader reader = null;
        //        try
        //        {
        //            connection.Open();
        //            command.CommandText = $"SELECT * FROM {_tableName} WHERE ID = @id;";
        //            command.Parameters.AddWithValue("@id", taskId);
        //            reader = command.ExecuteReader();
        //            if (reader.Read())
        //            {
        //                result = ConvertReaderToTask(reader);
        //            }

        //            if (result != null)
        //                Log.Info($"Task {taskId} selected successfully.");
        //        }
        //        catch (Exception ex)
        //        {
        //            Log.Error($"Error selecting task {taskId}.", ex);
        //        }
        //        finally
        //        {
        //            reader?.Close();
        //            command.Dispose();
        //            connection.Close();
        //        }
        //        return result;
        //    }
        //}

        public bool Insert(TaskDAL task)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                var command = new SQLiteCommand(null, connection);
                int rows = -1;
                try
                {
                    connection.Open();
                    command.CommandText =
                        $"INSERT INTO {_tableName} " +
                        $"({TaskDAL.IdColumnName}, {TaskDAL.TitleColumnName}, {TaskDAL.DescriptionColumnName}, " +
                        $"{TaskDAL.AssigneeIdColumnName}, {TaskDAL.CreationTimeColumnName}, {TaskDAL.DueDateColumnName}) " +
                        $"VALUES (@id, @title, @desc, @assignee, @creation, @due);";

                    command.Parameters.AddWithValue("@id", task.Id);
                    command.Parameters.AddWithValue("@title", task.Title);
                    command.Parameters.AddWithValue("@desc", task.Description);
                    command.Parameters.AddWithValue("@assignee", task.AssigneeId);
                    command.Parameters.AddWithValue("@creation", task.CreationTime.ToString());
                    command.Parameters.AddWithValue("@due", task.DueDate.ToString());

                    rows = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    Log.Error($"Error inserting task {task.Id}.", ex);
                }
                finally
                {
                    command.Dispose();
                    connection.Close();
                }

                if (rows > 0)
                    Log.Info($"Task {task.Id} inserted successfully.");
                else
                    Log.Warn($"Failed to insert task {task.Id}.");

                return rows > 0;
            }
        }

        public bool Remove(long taskId)
        {
            return ExecuteUpdate(taskId, $"DELETE FROM {_tableName} WHERE {TaskDAL.IdColumnName} = @id;", null);
        }

        public bool UpdateTitle(long taskId, string newTitle)
        {
            return ExecuteUpdate(taskId,
                $"UPDATE {_tableName} SET {TaskDAL.TitleColumnName} = @val WHERE {TaskDAL.IdColumnName} = @id;",
                new SQLiteParameter("@val", newTitle));
        }

        public bool UpdateDescription(long taskId, string newDesc)
        {
            return ExecuteUpdate(taskId,
                $"UPDATE {_tableName} SET {TaskDAL.DescriptionColumnName} = @val WHERE {TaskDAL.IdColumnName} = @id;",
                new SQLiteParameter("@val", newDesc));
        }

        public bool UpdateAssigneeId(long taskId, long newAssignee)
        {
            return ExecuteUpdate(taskId,
                $"UPDATE {_tableName} SET {TaskDAL.AssigneeIdColumnName} = @val WHERE {TaskDAL.IdColumnName} = @id;",
                new SQLiteParameter("@val", newAssignee));
        }

        public bool UpdateDueDate(long taskId, DateTime newDue)
        {
            return ExecuteUpdate(taskId,
                $"UPDATE {_tableName} SET {TaskDAL.DueDateColumnName} = @val WHERE {TaskDAL.IdColumnName} = @id;",
                new SQLiteParameter("@val", newDue.ToString("o")));
        }

        private bool ExecuteUpdate(long taskId, string sql, SQLiteParameter param)
        {
           using (var connection = new SQLiteConnection(_connectionString))
           using (var command = new SQLiteCommand(sql, connection))
           {
               command.Parameters.AddWithValue("@id", taskId);
               if (param != null)
                   command.Parameters.Add(param);

               int affected = -1;
               try
               {
                   connection.Open();
                   affected = command.ExecuteNonQuery();
               }
               catch (Exception ex)
               {
                   Log.Error($"Error executing update on Task {taskId}.", ex);
               }

               if (affected > 0)
               {
                   Log.Info($"Task {taskId} updated successfully.");
                   return true;
               }
               else
               {
                   Log.Warn($"No rows affected for Task {taskId}.");
                   return false;
               }
           }
        }
    }
}
