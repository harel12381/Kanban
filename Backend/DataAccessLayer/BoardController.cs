using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Reflection;
using log4net;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class BoardController
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private const string BoardTableName = "Boards";
        private const string MembershipTableName = "BoardMembers";
        private readonly string _connectionString;
        private readonly string _tableName;
        private readonly ColumnController _columnController = new ColumnController();

        /// <summary>
        /// Initializes a new instance of BoardController.
        /// </summary>
        public BoardController()
        {
            Log.Info("BoardController constructor called.");
            string path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "kanban.db"));
            _connectionString = $"Data Source={path}; Version=3;";
            _tableName = BoardTableName;
            CreateTableIfNotExists();
        }
        private void CreateTableIfNotExists()
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(
                    $"CREATE TABLE IF NOT EXISTS {BoardTableName} (" +
                    $"{BoardDAL.BoardIdColumnName} INTEGER PRIMARY KEY, " +
                    $"{BoardDAL.OwnerIdColumnName} INTEGER NOT NULL, " +
                    $"{BoardDAL.NameColumnName} TEXT NOT NULL, " +
                    $"{BoardDAL.NextTaskIdColumnName} INTEGER NOT NULL);", connection);
                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                    Log.Info($"Table {BoardTableName} created or already exists.");
                }
                catch (Exception ex)
                {
                    Log.Error($"Error creating table {BoardTableName}.", ex);
                    throw;
                }
                finally
                {
                    command.Dispose();
                    connection.Close();
                }
            }
        }

        private BoardDAL ConvertReaderToBoardDAL(SQLiteDataReader reader)
        {
            BoardDAL ret = new BoardDAL(
                        (long)reader.GetValue(0),
                        (long)reader.GetValue(1),
                        (string)reader.GetValue(2),
                        (long)reader.GetValue(3));
            ret.IsPersisted = true;
            for (int i = 0; i < BoardDAL.columnNames.Length; i++)
                ret.Columns[i] = _columnController.Select(ret.Id, BoardDAL.columnNames[i]);
            return ret;
        }


        /// <summary>
        /// Retrieves all boards.
        /// </summary>
        public List<BoardDAL> SelectAll()
        {
            var results = new List<BoardDAL>();
            using var connection = new SQLiteConnection(_connectionString);
            using var command = new SQLiteCommand($"SELECT * FROM {_tableName};", connection);
            SQLiteDataReader reader = null;
            try
            {
                connection.Open();
                reader = command.ExecuteReader();
                while (reader.Read())
                {
                    BoardDAL board = ConvertReaderToBoardDAL(reader);
                    results.Add(board);
                }
                Log.Info("All boards selected successfully.");
            }
            catch (Exception ex)
            {
                Log.Error("Error selecting all boards.", ex);
            }
            finally
            {
                reader?.Close();
                command.Dispose();
                connection.Close();
            }
            return results;
        }

        /// <summary>
        /// Retrieves all boards for a specific user.
        /// </summary>
        /// <param name="user">The user whose boards are to be retrieved.</param>
        /// <returns>List of BoardDAL objects.</returns>
        public List<BoardDAL> SelectAll(UserDAL user)
        {
            Log.Info($"Selecting boards for user {user.Id}.");
            List<BoardDAL> results = new List<BoardDAL>();
            using (var connection = new SQLiteConnection(_connectionString))
            {
                SQLiteCommand command = null;
                SQLiteDataReader reader = null;
                try
                {
                    connection.Open();
                    command = new SQLiteCommand($"SELECT * FROM {MembershipTableName} WHERE UserID = @userId;", connection);
                    command.Parameters.AddWithValue("@userId", user.Id);
                    reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        results.Add(ConvertReaderToBoardDAL(reader));

                    }
                    Log.Info($"Successfully retrieved boards for user {user.Id}.");
                }
                catch (Exception ex)
                {
                    Log.Error($"Failed to retrieve boards for user {user.Id}.", ex);
                    throw;
                }
                finally
                {
                    reader?.Close();
                    command.Dispose();
                    connection.Close();
                }
            }
            return results;
        }

        /// <summary>
        /// Inserts a new board into the database.
        /// </summary>
        /// <param name="board">The BoardDAL object to insert.</param>
        /// <returns>True if the insert succeeded; otherwise false.</returns>
        public bool Insert(BoardDAL board)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                var command = new SQLiteCommand(null, connection);
                try
                {
                    connection.Open();
                    command.CommandText =
                        $"INSERT INTO {BoardTableName} ({BoardDAL.BoardIdColumnName}, {BoardDAL.OwnerIdColumnName}, {BoardDAL.NameColumnName}, {BoardDAL.NextTaskIdColumnName}) VALUES (@id, @owner, @name, @next);";

                    command.Parameters.AddWithValue("@id", board.Id);
                    command.Parameters.AddWithValue("@owner", board.OwnerID);
                    command.Parameters.AddWithValue("@name", board.Name);
                    command.Parameters.AddWithValue("@next", board.NextTaskID);

                    int rows = command.ExecuteNonQuery();
                    return rows > 0;
                }
                catch (Exception ex)
                {
                    Log.Error("Error inserting board.", ex);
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
        /// Deletes a board from the database.
        /// </summary>
        /// <param name="boardId">The ID of the board to delete.</param>
        /// <returns>True if the delete succeeded; otherwise false.</returns>
        public bool Remove(long boardId)
        {
            return ExecuteNonQuery($"DELETE FROM {BoardTableName} WHERE {BoardDAL.BoardIdColumnName} = @id;",new SQLiteParameter("@id", boardId));
        }

        /// <summary>
        /// Updates a specified column of a board in the database.
        /// </summary>
        /// <param name="id">The ID of the board to update.</param>
        /// <param name="columnName">The column name to update.</param>
        /// <param name="value">The new value to set.</param>
        /// <returns>True if the update succeeded; otherwise false.</returns>
        public bool UpdateBoard(long id, string columnName, object value)
        {
            return ExecuteNonQuery(
                $"UPDATE {BoardTableName} SET {columnName} = @value WHERE Id = @id;",
                new SQLiteParameter("@value", value),
                new SQLiteParameter("@id", id)
            );
        }

        /// <summary>
        /// Transfers board ownership to a new user.
        /// </summary>
        /// <param name="boardId">The board's ID.</param>
        /// <param name="newOwnerId">The new owner's ID.</param>
        /// <returns>True if the update succeeded; otherwise false.</returns>
        public bool TransferBoard(long boardId, long newOwnerId)
        {
            return UpdateBoard(boardId, "OwnerID", newOwnerId);
        }

        /// <summary>
        /// Executes a non-query command with given parameters.
        /// </summary>
        /// <param name="commandText">SQL command text.</param>
        /// <param name="parameters">SQL parameters.</param>
        /// <returns>True if rows were affected; otherwise false.</returns>
        private bool ExecuteNonQuery(string commandText, params SQLiteParameter[] parameters)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            using (var command = new SQLiteCommand(commandText, connection))
            {
                command.Parameters.AddRange(parameters);
                try
                {
                    connection.Open();
                    int rows = command.ExecuteNonQuery();
                    return rows > 0;
                }
                catch (Exception ex)
                {
                    Log.Error("Error executing non-query command.", ex);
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
                    command.CommandText = $"DELETE FROM {BoardTableName};";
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
