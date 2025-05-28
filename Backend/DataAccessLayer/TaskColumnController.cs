using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using log4net;
using System.Data.SQLite;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class TaskColumnController
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private const String TaskColumnTableName = "TaskColumn";
        private readonly string _connectionString;
        private readonly string _tableName;

        /// <summary>
        /// 
        /// </summary>
        /// <summary>
        /// Initializes a new instance of the TaskColumnController class.
        /// Sets up the connection string and table name for task column data access.
        /// </summary>
        public TaskColumnController()
        {
            Log.Info("TaskColumnController constructor called.");
            string path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "kanban.db"));
            this._connectionString = $"Data Source={path}; Version=3;";
            this._tableName = TaskColumnTableName;
        }

        /// <summary>
        /// Inserts a new task-column mapping into the database.
        /// </summary>
        /// <param name="taskCol">The TaskColumnDAL object representing the mapping to insert.</param>
        /// <returns>True if the insertion was successful; otherwise, false.</returns>
        public bool Insert(TaskColumnDAL taskCol)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                command.CommandText = $"INSERT INTO {this._tableName} ({TaskColumnDAL.BoardIdColumnName},{TaskColumnDAL.TaskIdColumnName},{TaskColumnDAL.ColumnNameColumnName}) VALUES (@bidVal , @tidVal, @cnVal)";
                command.Parameters.AddWithValue("@bidVal", taskCol.BoardId);
                command.Parameters.AddWithValue("@tidVal", taskCol.TaskId);
                command.Parameters.AddWithValue("@cnVal", taskCol.ColumnName);
                try
                {
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    Log.Info($"Task column '{taskCol.ColumnName}' inserted successfully.");
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    Log.Error("Error occurred while inserting task column.", ex);
                    return false;
                }
                finally
                {
                    command.Dispose();
                    connection.Close();
                }
            }
        }

        /// <summary>
        /// Deletes a task-column mapping from the database based on the specified boardId and taskId.
        /// </summary>
        /// <param name="boardId">The unique identifier of the board associated with the task-column mapping to delete.</param>
        /// <param name="taskId">The unique identifier of the task associated with the task-column mapping to delete.</param>
        /// <returns>True if the deletion was successful; otherwise, false.</returns>
        public bool Delete(long boardId, long taskId)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                command.CommandText = $"DELETE FROM {this._tableName} WHERE {TaskColumnDAL.BoardIdColumnName}=@bidVal AND {TaskColumnDAL.TaskIdColumnName}=@tidVal";
                command.Parameters.AddWithValue("@bidVal", boardId);
                command.Parameters.AddWithValue("@tidVal", taskId);
                try
                {
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    Log.Info($"Task column with TaskId {taskId} deleted successfully.");
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    Log.Error("Error occurred while deleting task column.", ex);
                    return false;
                }
                finally
                {
                    command.Dispose();
                    connection.Close();
                }
            }
        }

    }
}
