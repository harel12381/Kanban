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
        /// Initializes a new instance of the TaskColumnController class.
        /// Sets up the connection string and table name for task column data access.
        /// </summary>
        public TaskColumnController()
        {
            Log.Info("TaskColumnController constructor called.");
            string path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "kanban.db"));
            this._connectionString = $"Data Source={path}; Version=3;";
            this._tableName = TaskColumnTableName;
            CreateTableIfNotExists();
        }

        private void CreateTableIfNotExists()
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                command.CommandText = $"CREATE TABLE IF NOT EXISTS {this._tableName} " +
                                      $"({TaskColumnDAL.BoardIdColumnName} INTEGER NOT NULL, " +
                                      $"{TaskColumnDAL.TaskIdColumnName} INTEGER NOT NULL," +
                                      $" {TaskColumnDAL.ColumnNameColumnName} TEXT NOT NULL," +
                                      $" PRIMARY KEY ({TaskColumnDAL.BoardIdColumnName}, {TaskColumnDAL.TaskIdColumnName}));";
                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                    Log.Info("Task column table created or already exists.");
                }
                catch (Exception ex)
                {
                    Log.Error("Error occurred while creating task column table.", ex);
                }
                finally
                {
                    command.Dispose();
                    connection.Close();
                }
            }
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

        /// <summary>
        /// Updates the name of the task column for the specified board and task in the database.
        /// </summary>
        /// <param name="boardId">The unique identifier of the board.</param>
        /// <param name="taskId">The unique identifier of the task.</param>
        /// <param name="newColumnName">The new column name.</param>
        /// <returns>True if the update was successful; otherwise, false.</returns>
        public bool UpdateColumnName(long boardId, long taskId, string newColumnName)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                command.CommandText = $"UPDATE {this._tableName} SET {TaskColumnDAL.ColumnNameColumnName}=@cnVal WHERE {TaskColumnDAL.BoardIdColumnName}=@bidVal AND {TaskColumnDAL.TaskIdColumnName}=@tidVal";
                command.Parameters.AddWithValue("@bidVal", boardId);
                command.Parameters.AddWithValue("@tidVal", taskId);
                command.Parameters.AddWithValue("@cnVal", newColumnName);
                try
                {
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    Log.Info($"Task column name updated successfully for TaskId {taskId}.");
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    Log.Error("Error occurred while updating task column name.", ex);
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
        /// Retrieves the column name associated with a specific task in a given board from the database.
        /// </summary>
        /// <param name="boardId">The unique identifier of the board.</param>
        /// <param name="taskId">The unique identifier of the task.</param>
        /// <returns>The column if found; otherwise, null.</returns>
        public TaskColumnDAL Select(long boardId, long taskId)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                command.CommandText = $"SELECT * FROM {this._tableName} WHERE {TaskColumnDAL.BoardIdColumnName}=@bidVal AND {TaskColumnDAL.TaskIdColumnName}=@tidVal";
                command.Parameters.AddWithValue("@bidVal", boardId);
                command.Parameters.AddWithValue("@tidVal", taskId);
                SQLiteDataReader reader = null;
                try
                {
                    connection.Open();
                    reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        string columnName = reader.GetString(2);
                        Log.Info($"Task column found for TaskId {taskId} in BoardId {boardId}.");
                        TaskColumnDAL ret = new TaskColumnDAL(boardId, taskId, columnName);
                        ret.IsPersisted = true;
                        return ret;
                    }
                    else
                    {
                        Log.Warn($"No task column found for TaskId {taskId} in BoardId {boardId}.");
                        return null;
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("Error occurred while selecting task column.", ex);
                    return null;
                }
                finally
                {
                    reader?.Close();
                    command.Dispose();
                    connection.Close();
                }
            }
        }
        /// <summary>
        /// Deletes all user data from the database.
        /// </summary>
        public void DeleteAllData()
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                try
                {
                    connection.Open();
                    command.CommandText = $"DELETE FROM {TaskColumnTableName};";
                    command.ExecuteNonQuery();
                    Log.Info("All user data deleted successfully.");
                }
                catch (Exception ex)
                {
                    Log.Error("Error occurred while deleting all user data from the database.", ex);
                    throw;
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
