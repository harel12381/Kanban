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

        /// <summary>
        /// Initializes a new instance of BoardController.
        /// </summary>
        public BoardController()
        {
            Log.Info("BoardController constructor called.");
            string path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "kanban.db"));
            _connectionString = $"Data Source={path}; Version=3;";
            _tableName = BoardTableName;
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
                    var board = new BoardDAL(
                        reader.GetInt64(0),
                        reader.GetInt64(1),
                        reader.GetString(2),
                        reader.GetInt64(3));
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
                connection.Close();
            }
            return results;
        }
    }
}
