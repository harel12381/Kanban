using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using log4net;
using System.IO;
using System.Data.SQLite;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class BoardMemberController
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private const String BoardMemberTableName = "BoardMember";
        private readonly string _connectionString;
        private readonly string _tableName;

        public BoardMemberController()
        {
            Log.Info("BoardMemberController constructor called.");
            string path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "kanban.db"));
            this._connectionString = $"Data Source={path}; Version=3;";
            this._tableName = BoardMemberTableName;
            CreateTableIfNotExist();
        }


        private void CreateTableIfNotExist()
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                command.CommandText = $"CREATE TABLE IF NOT EXISTS {BoardMemberTableName}" +
                    $" ({BoardMemberDAL.BoardIdColumnName} INTEGER NOT NULL," +
                    $" {BoardMemberDAL.UserIdColumnName} INTEGER NOT NULL, " +
                    $"PRIMARY KEY ({BoardMemberDAL.BoardIdColumnName}, {BoardMemberDAL.UserIdColumnName}));";
                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                    Log.Info("BoardMember table created successfully or already exists.");
                }
                catch (Exception e)
                {
                    Log.Error("Error creating BoardMember table: " ,e);
                    throw new InvalidOperationException("Error creating BoardMember table");
                }
                finally
                {
                    command.Dispose();
                    connection.Close();
                }
            }

        }

        /// <summary>
        /// Converts a SQLiteDataReader row into a BoardMemberDAL object.
        /// Expects the reader to contain BoardID and UserID columns at positions 0 and 1 respectively.
        /// </summary>
        /// <param name="dataReader">The SQLiteDataReader positioned at the row to convert.</param>
        /// <returns>A BoardMemberDAL object representing the current row in the data reader.</returns>
        private BoardMemberDAL ConvertReaderToBoardMember(SQLiteDataReader dataReader)
        {
            BoardMemberDAL ret = new BoardMemberDAL((long)dataReader.GetValue(0), (long)dataReader.GetValue(1));
            ret.IsPersisted = true;
            return ret;
        }


        /// <summary>
        /// Retrieves all BoardMemberDAL records for a specific board.
        /// </summary>
        /// <param name="boardId">The identifier of the board whose members are to be retrieved.</param>
        /// <returns>A list of BoardMemberDAL objects representing all members of the specified board.</returns>
        /// <exception cref="Exception">Thrown if an error occurs while retrieving the records from the database.</exception>
        public List<BoardMemberDAL> SelectAllInBoard(long boardId)
        {
            List<BoardMemberDAL> results = new List<BoardMemberDAL>();
            using (var connection = new SQLiteConnection(_connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                command.CommandText = $"SELECT * FROM {_tableName} WHERE {BoardMemberDAL.BoardIdColumnName} = @bidVal";
                command.Parameters.AddWithValue(@"bidVal", boardId);
                SQLiteDataReader dataReader = null;
                try
                {
                    connection.Open();
                    dataReader = command.ExecuteReader();
                    while (dataReader.Read())
                        results.Add(ConvertReaderToBoardMember(dataReader));
                    Log.Info($"All board members of {boardId} selected successfully.");
                }
                catch (Exception e)
                {
                    Log.Error("Error selecting all board members: " + e.Message);
                    throw new InvalidOperationException("Error selecting all board members");
                }
                finally
                {
                    dataReader?.Close();
                    command.Dispose();
                    connection.Close();
                }
                return results;
            }
        }

        /// <summary>
        /// Retrieves a single BoardMemberDAL record corresponding to the specified board and user IDs.
        /// </summary>
        /// <param name="boardId">The identifier of the board to search.</param>
        /// <param name="userId">The identifier of the user to search.</param>
        /// <returns>The matching BoardMemberDAL instance, or null if not found.</returns>
        /// <exception cref="Exception">
        /// Thrown if an error occurs while retrieving the record from the database.
        /// </exception>
        public BoardMemberDAL Select(long boardId, long userId)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                command.CommandText = $"SELECT * FROM {_tableName} WHERE {BoardMemberDAL.BoardIdColumnName} = @boardId AND {BoardMemberDAL.UserIdColumnName} = @userId";
                command.Parameters.AddWithValue(@"boardId", boardId);
                command.Parameters.AddWithValue(@"userId", userId);
                SQLiteDataReader dataReader = null;
                try
                {
                    connection.Open();
                    dataReader = command.ExecuteReader();
                    if (dataReader.Read())
                    {
                        Log.Info($"BoardMemberDAL with BoardId: {boardId}, UserId: {userId} selected successfully.");
                        return ConvertReaderToBoardMember(dataReader);
                    }
                    else
                    {
                        Log.Warn($"No BoardMemberDAL found with BoardId: {boardId}, UserId: {userId}.");
                        return null;
                    }
                }
                catch(Exception e)
                {
                    Log.Error($"Error selecting BoardMemberDAL with BoardId: {boardId}, UserId: {userId}.");
                    throw new InvalidOperationException("Error selecting BoardMemberDAL");
                }
                finally
                {
                    dataReader?.Close();
                    command.Dispose();
                    connection.Close();
                }
            }
        }

        /// <summary>
        /// Inserts a new BoardMemberDAL record into the BoardMember table.
        /// </summary>
        /// <param name="bm">The BoardMemberDAL instance to insert.</param>
        /// <returns>True if the insert was successful, false otherwise.</returns>
        /// <exception cref="Exception">Thrown if an error occurs while inserting the record.</exception>
        public bool Insert(BoardMemberDAL bm)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                command.CommandText = $"INSERT INTO {_tableName} ({BoardMemberDAL.BoardIdColumnName}, {BoardMemberDAL.UserIdColumnName}) VALUES (@boardId, @userId)";
                command.Parameters.AddWithValue(@"boardId", bm.BoardId);
                command.Parameters.AddWithValue(@"userId", bm.UserId);
                try
                {
                    connection.Open();
                    int res = command.ExecuteNonQuery();
                    if (res > 0)
                    {
                        Log.Info($"BoardMemberDAL with BoardId: {bm.BoardId}, UserId: {bm.UserId} inserted successfully.");
                        return true;
                    }
                    else
                    {
                        Log.Warn($"Failed to insert BoardMemberDAL with BoardId: {bm.BoardId}, UserId: {bm.UserId}.");
                        return false;
                    }
                }
                catch (Exception e)
                {
                    Log.Error($"Error inserting BoardMemberDAL with BoardId: {bm.BoardId}, UserId: {bm.UserId}: {e.Message}");
                    throw new InvalidOperationException("Error inserting BoardMemberDAL");
                }
                finally
                {
                    command.Dispose();
                    connection.Close();
                }
            }
        }

        /// <summary>
        /// Deletes a BoardMemberDAL record from the BoardMember table.
        /// </summary>
        /// <param name="bm">The BoardMemberDAL instance to delete.</param>
        /// <returns>True if the delete was successful, false otherwise.</returns>
        /// <exception cref="Exception">Thrown if an error occurs while deleting the record.</exception>
        public bool Delete(BoardMemberDAL bm)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                command.CommandText = $"DELETE FROM {_tableName} WHERE {BoardMemberDAL.BoardIdColumnName} = @boardId AND {BoardMemberDAL.UserIdColumnName} = @userId";
                command.Parameters.AddWithValue(@"boardId", bm.BoardId);
                command.Parameters.AddWithValue(@"userId", bm.UserId);
                try
                {
                    connection.Open();
                    int res = command.ExecuteNonQuery();
                    if (res > 0)
                    {
                        Log.Info($"BoardMemberDAL with BoardId: {bm.BoardId}, UserId: {bm.UserId} deleted successfully.");
                        return true;
                    }
                    else
                    {
                        Log.Warn($"Failed to delete BoardMemberDAL with BoardId: {bm.BoardId}, UserId: {bm.UserId}.");
                        return false;
                    }
                }
                catch (Exception e)
                {
                    Log.Error($"Error deleting BoardMemberDAL with BoardId: {bm.BoardId}, UserId: {bm.UserId}: {e.Message}");
                    throw new InvalidOperationException("Error deleting BoardMemberDAL");
                }
                finally
                {
                    command.Dispose();
                    connection.Close();
                }
            }
        }

        /// <summary>
        /// Deletes all BoardMemberDAL records associated with a specific board ID.
        /// </summary>
        /// <param name="boardId">The identifier of the board whose members are to be deleted.</param>
        /// <returns>True if at least one record was deleted, false otherwise.</returns>
        /// <exception cref="InvalidOperationException">Thrown if an error occurs while deleting the records.</exception>
        public bool DeleteAll(long boardId)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                command.CommandText = $"DELETE FROM {_tableName} WHERE {BoardMemberDAL.BoardIdColumnName} = @boardId";
                command.Parameters.AddWithValue(@"boardId", boardId);
                try
                {
                    connection.Open();
                    int res = command.ExecuteNonQuery();
                    if (res > 0)
                    {
                        Log.Info($"All BoardMemberDAL records for BoardId: {boardId} deleted successfully.");
                        return true;
                    }
                    else
                    {
                        Log.Warn($"No BoardMemberDAL records found for deletion with BoardId: {boardId}.");
                        return false;
                    }
                }
                catch (Exception e)
                {
                    Log.Error($"Error deleting all BoardMemberDAL records for BoardId: {boardId}: {e.Message}");
                    throw new InvalidOperationException("Error deleting all BoardMemberDAL records");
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
                    command.CommandText = $"DELETE FROM {BoardMemberTableName};";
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
