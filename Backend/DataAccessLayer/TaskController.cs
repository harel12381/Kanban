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
        private readonly TaskColumnController _taskColumnController;

        /// <summary>
        /// Initializes a new instance of TaskController, setting up the database connection string.
        /// </summary>
        public TaskController()
        {
            Log.Info("TaskController constructor called.");
            string path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "kanban.db"));
            _connectionString = $"Data Source={path}; Version=3;";
            _taskColumnController = new TaskColumnController();
            _tableName = TaskTableName;
            CreateTableIfNotExists();
        }
        private void CreateTableIfNotExists()
        {
            Log.Info("Creating Task table if it does not exist.");
            using (var connection = new SQLiteConnection(_connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                command.CommandText = $"CREATE TABLE IF NOT EXISTS {_tableName} " +
                                      $"({TaskDAL.IdColumnName} INTEGER NOT NULL, " +
                                      $"{TaskDAL.BoardIdColumnName} INTEGER NOT NULL, " +
                                      $"{TaskDAL.TitleColumnName} TEXT NOT NULL, " +
                                      $"{TaskDAL.DescriptionColumnName} TEXT NOT NULL, " +
                                      $"{TaskDAL.AssigneeIdColumnName} INTEGER NOT NULL, " +
                                      $"{TaskDAL.CreationTimeColumnName} TEXT NOT NULL, " +
                                      $"{TaskDAL.DueDateColumnName} TEXT NOT NULL," +
                                      $"PRIMARY KEY ({TaskDAL.IdColumnName},{TaskDAL.BoardIdColumnName}));";
                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                    Log.Info("Task table created successfully or already exists.");
                }
                catch (Exception ex)
                {
                    Log.Error("Error creating Task table.", ex);
                    throw;
                }
                finally
                {
                    command.Dispose();
                    connection.Close();
                }
            }
        }

        /// <summary>
        /// Converts a SQLiteDataReader row into a TaskDAL object.
        /// </summary>
        /// <param name="reader">The data reader positioned at a valid row.</param>
        /// <returns>A TaskDAL instance populated with data from the current row.</returns>
        private TaskDAL ConvertReaderToTask(SQLiteDataReader reader)
        {
            TaskDAL task = new TaskDAL(
            (long) reader.GetValue(0),           // ID
            (long) reader.GetValue(1),           // baordID
            reader.GetString(2),           // Title
            reader.GetString(3),           // Description
            (long) reader.GetValue(4),           // AssigneeId
            DateTime.Parse(reader.GetString(5)), // CreationTime
            DateTime.Parse(reader.GetString(6))  // DueDate
            );
            task.IsPersisted = true;
            task.TaskCol = _taskColumnController.Select(task.BoardId, task.Id);
            return task;
        }


        /// <summary>
        /// Retrieves all tasks from the database.
        /// </summary>
        /// <returns>A list of TaskDAL objects.</returns>
        public List<TaskDAL> SelectAll(long boardId)
        {
            Log.Info("Selecting all tasks from the database.");
            List<TaskDAL> results = new List<TaskDAL>();
            using (var connection = new SQLiteConnection(_connectionString))
            {
                var command = new SQLiteCommand(null, connection);
                SQLiteDataReader reader = null;
                try
                {
                    connection.Open();
                    command.CommandText = $"SELECT * FROM {_tableName} WHERE {TaskDAL.BoardIdColumnName} = @bidVal ;";
                    command.Parameters.AddWithValue("@bidVal", boardId);
                    reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        results.Add(ConvertReaderToTask(reader));
                    }
                    Log.Info("All tasks selected successfully.");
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
                return results;
            }
        }

        /// <summary>
        /// Deletes all tasks from the specified board, including their task-column mappings.
        /// </summary>
        /// <param name="boardId">The ID of the board whose tasks should be deleted.</param>
        /// <returns>True if at least one task was deleted; otherwise, false.</returns>
        public bool RemoveAll(long boardId)
        {
            Log.Info($"Deleting all tasks from board {boardId} in the database.");
            using (var connection = new SQLiteConnection(_connectionString))
            using (var command = new SQLiteCommand(null, connection))
            {
                command.CommandText = $"DELETE FROM {_tableName} WHERE {TaskDAL.BoardIdColumnName} = @boardId;";
                command.Parameters.AddWithValue("@boardId", boardId);
                int affectedRows = -1;
                try
                {
                    connection.Open();
                    affectedRows = command.ExecuteNonQuery();
                    if (affectedRows > 0)
                        Log.Info($"All tasks from board {boardId} deleted successfully.");
                    else
                        Log.Warn($"No tasks found for board {boardId} to delete.");
                    return true;
                }
                catch (Exception ex)
                {
                    Log.Error($"Error deleting tasks from board {boardId}.", ex);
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
        /// Selects a specific task from the database by its ID and board ID.
        /// </summary>
        /// <param name="boardId"></param>
        /// <param name="taskId"></param>
        /// <returns></returns>
        public TaskDAL Select(long boardId, long taskId)
        {
            TaskDAL result = null;
            using (var connection = new SQLiteConnection(_connectionString))
            {
                var command = new SQLiteCommand(null, connection);
                SQLiteDataReader reader = null;
                try
                {
                    connection.Open();
                    command.CommandText = $"SELECT * FROM {_tableName} WHERE {TaskDAL.IdColumnName} = @id AND {TaskDAL.BoardIdColumnName} = @boardId;";
                    command.Parameters.AddWithValue("@id", taskId);
                    command.Parameters.AddWithValue("@boardId", boardId);
                    reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        result = ConvertReaderToTask(reader);
                    }

                    if (result != null)
                        Log.Info($"Task {taskId} form board {boardId} selected successfully.");

                    else
                        Log.Warn($"Task {taskId} form board {boardId} not found in the database.");
                }
                catch (Exception ex)
                {
                    Log.Error($"Error selecting task {taskId} form board {boardId}.", ex);
                }
                finally
                {
                    reader?.Close();
                    command.Dispose();
                    connection.Close();
                }
                return result;
            }
        }

        /// <summary>
        /// Inserts a new task into the database.
        /// </summary>
        /// <param name="boardId"> The ID of the board to which the task belongs.</param>
        /// <param name="task">The TaskDAL object to insert.</param>
        /// <returns>True if the insert succeeded; otherwise false.</returns>
        public bool Insert(long boardId, TaskDAL task)
        {
            Log.Info($"Inserting task {task.Id} to {boardId} into the database.");
            using (var connection = new SQLiteConnection(_connectionString))
            {
                var command = new SQLiteCommand(null, connection);
                int rows = -1;
                try
                {
                    connection.Open();
                    command.CommandText =
                        $"INSERT INTO {_tableName} " +
                        $"({TaskDAL.IdColumnName}, {TaskDAL.BoardIdColumnName}, {TaskDAL.TitleColumnName}, {TaskDAL.DescriptionColumnName}, " +
                        $"{TaskDAL.AssigneeIdColumnName}, {TaskDAL.CreationTimeColumnName}, {TaskDAL.DueDateColumnName}) " +
                        $"VALUES (@id, @boardId, @title, @desc, @assignee, @creation, @due);";

                    command.Parameters.AddWithValue("@id", task.Id);
                    command.Parameters.AddWithValue("@boardId", boardId);
                    command.Parameters.AddWithValue("@title", task.Title);
                    command.Parameters.AddWithValue("@desc", task.Description);
                    command.Parameters.AddWithValue("@assignee", task.AssigneeId);
                    command.Parameters.AddWithValue("@creation", task.CreationTime.ToString());
                    command.Parameters.AddWithValue("@due", task.DueDate.ToString());

                    rows = command.ExecuteNonQuery();
                    if (rows > 0)
                        Log.Info($"Task {task.Id} inserted to {boardId} successfully.");
                    else
                        Log.Warn($"Failed to insert task {task.Id} to {boardId}.");
                }
                catch (Exception ex)
                {
                    Log.Error($"Error inserting task {task.Id} to {boardId}.", ex);
                }
                finally
                {
                    command.Dispose();
                    connection.Close();
                }

                return rows > 0;
            }
        }

        /// <summary>
        /// Deletes a task from the database by its ID.
        /// </summary>
        /// <param name="taskId">The ID of the task to delete.</param>
        /// <param name="boardId"> The ID of the board to which the task belongs.</param>
        /// <returns>True if the delete succeeded; otherwise false.</returns>
        public bool Remove(long boardId, long taskId)
        {
            Log.Info($"Deleting task {taskId} form board {boardId} from the database.");
            return ExecuteUpdate(boardId, taskId,
                $"DELETE FROM {_tableName} WHERE {TaskDAL.IdColumnName} = @id AND {TaskDAL.BoardIdColumnName} = @boardId;",
                null);
        }

        /// <summary>
        /// Updates the title of an existing task.
        /// </summary>
        /// <param name="boardId"> The ID of the board to which the task belongs.</param>
        /// <param name="taskId">The ID of the task to update.</param>
        /// <param name="newTitle">The new title value.</param>
        /// <returns>True if the update succeeded; otherwise false.</returns>
        public bool UpdateTitle(long boardId, long taskId, string newTitle)
        {
            Log.Info($"Updating title for task {taskId} in board {boardId}.");
            return ExecuteUpdate(boardId, taskId,
                $"UPDATE {_tableName} SET {TaskDAL.TitleColumnName} = @val WHERE {TaskDAL.IdColumnName} = @id AND {TaskDAL.BoardIdColumnName} = @boardId;",
                new SQLiteParameter("@val", newTitle));
        }

        /// <summary>
        /// Updates the description of an existing task.
        /// </summary>
        /// <param name="boardId"> The ID of the board to which the task belongs.</param>
        /// <param name="taskId">The ID of the task to update.</param>
        /// <param name="newDesc">The new description value.</param>
        /// <returns>True if the update succeeded; otherwise false.</returns>
        public bool UpdateDescription(long boardId, long taskId, string newDesc)
        {
            Log.Info($"Updating description for task {taskId} in board {boardId}.");
            return ExecuteUpdate(boardId, taskId,
                $"UPDATE {_tableName} SET {TaskDAL.DescriptionColumnName} = @val WHERE {TaskDAL.IdColumnName} = @id AND {TaskDAL.BoardIdColumnName} = @boardId;",
                new SQLiteParameter("@val", newDesc));
        }

        /// <summary>
        /// Updates the assignee ID of an existing task.
        /// </summary>
        /// <param name="boardId"> The ID of the board to which the task belongs.</param>
        /// <param name="taskId">The ID of the task to update.</param>
        /// <param name="newAssignee">The new assignee ID.</param>
        /// <returns>True if the update succeeded; otherwise false.</returns>
        public bool UpdateAssigneeId(long boardId, long taskId, long newAssignee)
        {
            Log.Info($"Updating assignee for task {taskId} in board {boardId}.");
            return ExecuteUpdate(boardId, taskId,
                $"UPDATE {_tableName} SET {TaskDAL.AssigneeIdColumnName} = @val WHERE {TaskDAL.IdColumnName} = @id AND {TaskDAL.BoardIdColumnName} = @boardId;",
                new SQLiteParameter("@val", newAssignee));
        }

        /// <summary>
        /// Updates the due date of an existing task.
        /// </summary>
        /// <param name="boardId"> The ID of the board to which the task belongs.</param>
        /// <param name="taskId">The ID of the task to update.</param>
        /// <param name="newDue">The new due date value.</param>
        /// <returns>True if the update succeeded; otherwise false.</returns>
        public bool UpdateDueDate(long boardId, long taskId, DateTime newDue)
        {
            Log.Info($"Updating duedate for task {taskId} in board {boardId}.");
            return ExecuteUpdate(boardId, taskId,
                $"UPDATE {_tableName} SET {TaskDAL.DueDateColumnName} = @val WHERE {TaskDAL.IdColumnName} = @id AND {TaskDAL.BoardIdColumnName} = @boardId;",
                new SQLiteParameter("@val", newDue.ToString()));
        }

        /// <summary>
        /// Executes an arbitrary update/delete SQL statement against a single task ID.
        /// </summary>
        /// <param name="boardId"> The ID of the board to which the task belongs.</param>
        /// <param name="taskId">The task ID to apply the SQL to.</param>
        /// <param name="sql">The SQL update/delete statement, with @id and optional @val placeholders.</param>
        /// <param name="param">Optional additional SQLiteParameter for the @val placeholder.</param>
        /// <returns>True if rows were affected; otherwise false.</returns>
        private bool ExecuteUpdate(long boardId, long taskId, string sql, SQLiteParameter param)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            using (var command = new SQLiteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", taskId);
                command.Parameters.AddWithValue("@boardId", boardId);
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
                    Log.Error($"Error executing update on Task {taskId} in board {boardId}.", ex);
                }
                finally
                {
                    command.Dispose();
                    connection.Close();
                }

                if (affected > 0)
                {
                    Log.Info($"Task {taskId} updated in board {boardId} successfully.");
                    return true;
                }
                else
                {
                    Log.Warn($"No rows affected for Task {taskId} in board {boardId}.");
                    return false;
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
                    command.CommandText = $"DELETE FROM {TaskTableName};";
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
