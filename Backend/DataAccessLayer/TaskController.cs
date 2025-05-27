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


    }
}
