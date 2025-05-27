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

    }
}
