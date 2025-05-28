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
        }

        /// <summary>
        /// Converts a SQLiteDataReader row into a BoardMemberDAL object.
        /// Expects the reader to contain BoardID and UserID columns at positions 0 and 1 respectively.
        /// </summary>
        /// <param name="dataReader">The SQLiteDataReader positioned at the row to convert.</param>
        /// <returns>A BoardMemberDAL object representing the current row in the data reader.</returns>
        public BoardMemberDAL ConvertReaderToBoardMember(SQLiteDataReader dataReader)
        {
            return new BoardMemberDAL((long)dataReader.GetValue(0), (long)dataReader.GetValue(1));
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
                catch (SQLiteException e)
                {
                    Log.Error("Error selecting all board members: " + e.Message);
                    throw new Exception("Error selecting all board members");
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
                catch
                {
                    Log.Error($"Error selecting BoardMemberDAL with BoardId: {boardId}, UserId: {userId}.");
                    throw new Exception("Error selecting BoardMemberDAL");
                }
                finally
                {
                    dataReader?.Close();
                    command.Dispose();
                    connection.Close();
                }
            }
        }
    }
}
